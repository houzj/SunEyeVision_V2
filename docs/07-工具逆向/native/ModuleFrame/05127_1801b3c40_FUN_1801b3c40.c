
undefined8 * FUN_1801b3c40(undefined8 param_1,char param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)
           FUN_1801a49f0(param_1,&google::protobuf::SourceCodeInfo_Location::RTTI_Type_Descriptor,
                         0x70,param_4,0xfffffffffffffffe);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = google::protobuf::SourceCodeInfo_Location::vftable;
    puVar1[1] = 0;
    puVar1[3] = 0;
    puVar1[4] = 0;
    puVar1[6] = 0;
    puVar1[7] = 0;
    puVar1[0xb] = 0;
    puVar1[0xc] = 0;
    puVar1[0xd] = 0;
    FUN_1801c6250(puVar1);
  }
  if (param_2 == '\0') {
    FUN_1801a4990(param_1,puVar1,&LAB_1801b4f60);
  }
  return puVar1;
}

