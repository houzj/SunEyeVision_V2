
undefined8 *
FUN_1806d9dd0(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined *puStack_40;
  code *pcStack_38;
  undefined1 uStack_30;
  undefined *puStack_28;
  code *pcStack_20;
  undefined1 uStack_18;
  
  puVar1 = (undefined8 *)FUN_1806ca010(param_1[1],0xa8,param_3,param_4,0xfffffffffffffffe);
  func_0x000180746610(puVar1,0,0xa8);
  uVar2 = FUN_1806ca240(param_1[1],param_2);
  *puVar1 = uVar2;
  if (lRam000000018085ce38 != 2) {
    puStack_40 = &UNK_180761e68;
    pcStack_38 = FUN_1806ef5c0;
    uStack_30 = 0;
    FUN_1806c0250(0x18085ce38,&puStack_40);
    func_0x0001806e5570(&puStack_40);
  }
  puVar1[1] = uRam000000018085ce30;
  puVar1[2] = *param_1;
  uVar2 = FUN_180718a70();
  puVar1[0x12] = uVar2;
  if (lRam000000018085cd98 != 2) {
    puStack_28 = &UNK_180761e68;
    pcStack_20 = FUN_1806d7600;
    uStack_18 = 0;
    FUN_1806c0250(0x18085cd98,&puStack_28);
    func_0x0001806e5570(&puStack_28);
  }
  puVar1[0x13] = uRam000000018085cd90;
  uVar2 = FUN_180718b60();
  puVar1[0x14] = uVar2;
  *(undefined1 *)(puVar1 + 0x10) = 1;
  *(undefined4 *)((longlong)puVar1 + 0x7c) = 2;
  return puVar1;
}

