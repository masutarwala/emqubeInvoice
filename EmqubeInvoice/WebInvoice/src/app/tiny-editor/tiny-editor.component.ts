import {
	Component,
	OnDestroy,
	OnChanges,
	AfterViewInit,
	EventEmitter,
	Input,
	Output
} from "@angular/core";
import 'tinymce';
import 'tinymce/themes/modern';

import    'tinymce/plugins/table';
import    'tinymce/plugins/link';
import    'tinymce/plugins/autoresize/plugin.js';
import    'tinymce/plugins/charmap/plugin.js';
import    'tinymce/plugins/searchreplace/plugin.js';
import    'tinymce/plugins/lists/plugin.js';
import    'tinymce/plugins/advlist/plugin.js';
import    'tinymce/plugins/textcolor/plugin.js';
import    'tinymce/plugins/colorpicker/plugin.js';
import    'tinymce/plugins/code/plugin.js';
import    'tinymce/plugins/paste/plugin.js';


declare var tinymce: any;

@Component({
	selector: "simple-tiny",
	template: `<textarea style="width:50%;" id="{{elementId}}">{{content}}</textarea>`
})
export class TinyEditorComponent implements AfterViewInit, OnDestroy {
	@Input() elementId: string;
	@Input() content: string;
	@Output() onEditorChange = new EventEmitter<any>();

	editor;

	ngAfterViewInit() {
		tinymce.init({
			selector: `#${this.elementId}`,
			plugins: ["link paste table autoresize charmap searchreplace lists advlist textcolor colorpicker code"],
			
      
			skin_url: "/node_modules/tinymce/skins/lightgray",
			menubar: "edit insert view format table tools",
			setup: editor => {
				this.editor = editor;
				editor.on("Change", () => {
					const content = editor.getContent();
					this.onEditorChange.emit(content);
                });
                editor.on("Init", () => {
					setTimeout(() =>  editor.setContent(this.content), 4000); 
				
				});
			}
		});
	}

	ngOnDestroy() {
		tinymce.remove(this.editor);
	}
}