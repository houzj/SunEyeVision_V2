
int FUN_1800889e0(undefined8 param_1,undefined8 param_2,undefined4 *param_3)

{
  undefined *puVar1;
  longlong lVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  undefined *apuStack_70 [4];
  undefined *puStack_50;
  undefined1 auStack_48 [8];
  undefined *puStack_40;
  longlong lStack_38;
  longlong lStack_30;
  int iStack_24;
  undefined8 uStack_20;
  undefined8 uStack_18;
  undefined4 *puStack_10;
  
  iStack_24 = 0xffffffff;
  lStack_30 = 0;
  lStack_38 = 0;
  apuStack_70[0] = &UNK_180088a1e;
  uStack_20 = param_1;
  uStack_18 = param_2;
  puStack_10 = param_3;
  iStack_24 = FUN_180086930(param_1,param_2);
  puVar5 = auStack_48;
  if (iStack_24 == 0) {
    apuStack_70[0] = &UNK_180088a48;
    lStack_30 = func_0x0001800024d0(uStack_20);
    puVar5 = auStack_48;
    if (lStack_30 != 0) {
      puStack_40 = &UNK_1807c3fe4;
      puStack_50 = &UNK_180088a75;
      lVar3 = FUN_180746640();
      puVar1 = puStack_40;
      lVar3 = -lVar3;
      *(undefined **)((longlong)apuStack_70 + lVar3) = &UNK_180088a8b;
      uVar4 = func_0x000180090170(puVar1,auStack_48 + lVar3);
      lVar2 = lStack_30;
      *(undefined **)((longlong)apuStack_70 + lVar3) = &UNK_180088a9f;
      lStack_38 = FUN_180001bbc(lVar2,uVar4);
      puVar5 = auStack_48 + lVar3;
      if (lStack_38 == 0) {
        *puStack_10 = 0;
      }
      else {
        *puStack_10 = *(undefined4 *)(lStack_38 + 0x28);
      }
      iStack_24 = 0;
    }
  }
  else {
    iStack_24 = -1;
  }
  lVar3 = lStack_30;
  if (lStack_30 != 0) {
    *(undefined **)(puVar5 + -0x28) = &UNK_180088aed;
    FUN_180001158(lVar3);
  }
  return iStack_24;
}

