
undefined4 FUN_1801465c0(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 uVar1;
  undefined1 auStack_40 [8];
  undefined4 *puStack_38;
  int iStack_2c;
  longlong lStack_28;
  undefined8 uStack_20;
  undefined8 uStack_18;
  longlong lStack_8;
  
  iStack_2c = 0;
  puStack_38 = *(undefined4 **)(param_1 + 0x10);
  *(undefined8 *)(puStack_38 + 0xb2) = param_3;
  lStack_28 = param_1;
  uStack_20 = param_2;
  uStack_18 = param_3;
  iStack_2c = FUN_1801467e0(param_2);
  uVar1 = FUN_180148c2c();
  *(undefined8 *)(puStack_38 + 0x92) = uVar1;
  **(undefined8 **)(puStack_38 + 0x92) = 0;
  iStack_2c = func_0x00018014a194(*(undefined8 *)(puStack_38 + 0x92),puStack_38 + 2,0);
  iStack_2c = FUN_18014a72c(puStack_38 + 2,uStack_20);
  if ((iStack_2c == 0) &&
     (iStack_2c = func_0x00018014d3c0(puStack_38 + 2,0x80,FUN_180146840), iStack_2c == 0)) {
    iStack_2c = FUN_18014f1f8(auStack_40,0);
    **(longlong **)(puStack_38 + 0x92) = (longlong)auStack_40;
    iStack_2c = FUN_1801485bc(puStack_38 + 0x94,FUN_1801468c0,lStack_28);
    FUN_18014f264(auStack_40);
    FUN_18014f224(auStack_40);
    if (iStack_2c == 0) {
      *puStack_38 = 1;
      puStack_38[0xb0] = 0;
      return 0;
    }
  }
  iStack_2c = 0xffffffff;
  lStack_8 = *(longlong *)(puStack_38 + 0x92);
  if (*(longlong *)(lStack_8 + 0x40) != 0) {
    CloseHandle(*(undefined8 *)(lStack_8 + 0x40));
    *(undefined8 *)(lStack_8 + 0x40) = 0;
  }
  FUN_180148c6c(lStack_8);
  *(undefined8 *)(puStack_38 + 0x92) = 0;
  return 0;
}

