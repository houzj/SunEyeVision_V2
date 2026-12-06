
undefined8 *
FUN_1801c3f80(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = operator_new(0x40);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = google::protobuf::GeneratedCodeInfo_Annotation::vftable;
    puVar1[1] = 0;
    puVar1[3] = 0;
    puVar1[4] = 0;
    FUN_1801c6030(puVar1);
  }
  if (param_2 != 0) {
    FUN_1801b4a30(param_2,puVar1,param_3,param_4,uVar2);
  }
  return puVar1;
}

