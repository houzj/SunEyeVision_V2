
undefined8 *
FUN_1801c3c40(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = operator_new(0x50);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = google::protobuf::EnumValueOptions::vftable;
    FUN_1801dc850(puVar1 + 1);
    puVar1[4] = 0;
    puVar1[6] = 0;
    puVar1[7] = 0;
    puVar1[8] = 0;
    puVar1[5] = 0;
    *(undefined1 *)(puVar1 + 9) = 0;
  }
  if (param_2 != 0) {
    FUN_1801b4a30(param_2,puVar1,param_3,param_4,uVar2);
  }
  return puVar1;
}

