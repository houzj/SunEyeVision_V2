
undefined8 *
FUN_1801c3d30(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = operator_new(0x58);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = google::protobuf::FieldOptions::vftable;
    FUN_1801dc850(puVar1 + 1);
    puVar1[4] = 0;
    puVar1[7] = 0;
    puVar1[8] = 0;
    puVar1[9] = 0;
    *(undefined8 *)((longlong)puVar1 + 0x2c) = 0;
    *(undefined4 *)(puVar1 + 10) = 0;
    *(undefined4 *)((longlong)puVar1 + 0x34) = 0;
    *(undefined4 *)(puVar1 + 5) = 0;
  }
  if (param_2 != 0) {
    FUN_1801b4a30(param_2,puVar1,param_3,param_4,uVar2);
  }
  return puVar1;
}

