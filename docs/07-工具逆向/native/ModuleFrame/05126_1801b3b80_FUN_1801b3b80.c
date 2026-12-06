
undefined8 *
FUN_1801b3b80(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  
  if (param_1 == 0) {
    puVar1 = operator_new(0x28);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = google::protobuf::UninterpretedOption_NamePart::vftable;
      puVar1[1] = 0;
      FUN_1801c6370(puVar1);
    }
  }
  else {
    puVar1 = (undefined8 *)
             FUN_1801a49f0(param_1,&google::protobuf::UninterpretedOption_NamePart::
                                    RTTI_Type_Descriptor,0x28,param_4,0xfffffffffffffffe);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = google::protobuf::UninterpretedOption_NamePart::vftable;
      puVar1[1] = 0;
      FUN_1801c6370(puVar1);
    }
    FUN_1801a4990(param_1,puVar1,&LAB_1801b4f60);
  }
  return puVar1;
}

