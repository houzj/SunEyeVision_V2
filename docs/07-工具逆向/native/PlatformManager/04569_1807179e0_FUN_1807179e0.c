
void FUN_1807179e0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined *puStack_20;
  code *pcStack_18;
  undefined1 uStack_10;
  
  if (lRam000000018085ce38 != 2) {
    puStack_20 = &UNK_180761e68;
    pcStack_18 = FUN_1806ef5c0;
    uStack_10 = 0;
    FUN_1806c0250(0x18085ce38,&puStack_20,param_3,param_4,0xfffffffffffffffe);
    func_0x0001806e5570(&puStack_20);
  }
  *(undefined4 *)(param_1 + 0x2c) = 0;
  *(undefined8 *)(param_1 + 0x30) = uRam000000018085ce30;
  *(undefined8 *)(param_1 + 0x38) = uRam000000018085ce30;
  *(undefined2 *)(param_1 + 0x40) = 0;
  *(undefined1 *)(param_1 + 0x42) = 0;
  *(undefined4 *)(param_1 + 0x44) = 1;
  *(undefined8 *)(param_1 + 0x48) = uRam000000018085ce30;
  *(undefined1 *)(param_1 + 0x43) = 0;
  *(undefined4 *)(param_1 + 0x78) = 0;
  *(undefined8 *)(param_1 + 0x50) = uRam000000018085ce30;
  *(undefined8 *)(param_1 + 0x58) = uRam000000018085ce30;
  *(undefined4 *)(param_1 + 0x28) = 0;
  return;
}

