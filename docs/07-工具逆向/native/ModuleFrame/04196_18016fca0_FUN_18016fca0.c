
undefined8 FUN_18016fca0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  void *pvVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  if (param_1 == 0) {
    pvVar1 = operator_new(0x20);
    if (pvVar1 == (void *)0x0) {
      uVar2 = 0;
    }
    else {
      uVar2 = FUN_1801b5030(pvVar1);
    }
  }
  else {
    lVar3 = FUN_1801a49f0(param_1,&google::protobuf::DescriptorProto_ExtensionRange::
                                   RTTI_Type_Descriptor,0x20,param_4,0xfffffffffffffffe);
    if (lVar3 == 0) {
      uVar2 = 0;
    }
    else {
      uVar2 = FUN_1801b5030(lVar3);
    }
    FUN_1801a4990(param_1,uVar2,&LAB_1801b4f60);
  }
  return uVar2;
}

