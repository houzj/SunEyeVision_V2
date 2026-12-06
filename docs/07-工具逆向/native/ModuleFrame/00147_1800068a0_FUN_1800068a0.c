
undefined8 * FUN_1800068a0(longlong param_1)

{
  undefined8 *puVar1;
  
  if (param_1 != 0) {
    puVar1 = (undefined8 *)
             FUN_1801a49f0(param_1,&google::protobuf::internal::InternalMetadataWithArena::Container
                                    ::RTTI_Type_Descriptor,0x10);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = 0;
    }
    FUN_1801a4990(param_1,puVar1,FUN_180001b60);
    return puVar1;
  }
  puVar1 = operator_new(0x10);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = 0;
    return puVar1;
  }
  return (undefined8 *)0x0;
}

