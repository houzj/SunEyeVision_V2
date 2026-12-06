
longlong FUN_18008be80(undefined4 param_1,int param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined *puVar2;
  longlong lVar3;
  int iVar4;
  longlong lVar5;
  undefined8 uVar6;
  undefined *apuStack_80 [4];
  undefined *puStack_60;
  undefined1 auStack_58 [8];
  longlong lStack_50;
  undefined *puStack_48;
  undefined8 uStack_40;
  longlong lStack_38;
  longlong lStack_30;
  undefined4 uStack_28;
  int iStack_24;
  undefined8 uStack_20;
  undefined8 uStack_18;
  longlong lStack_10;
  
  lStack_30 = 0;
  lStack_38 = 0;
  apuStack_80[0] = &UNK_18008bebf;
  uStack_28 = param_1;
  iStack_24 = param_2;
  uStack_20 = param_3;
  uStack_18 = param_4;
  lStack_30 = FUN_18008ecf0(param_1,param_2,param_3,param_4);
  if (lStack_30 == 0) {
    lStack_10 = 0;
  }
  else {
    uStack_40 = uStack_18;
    apuStack_80[0] = &UNK_18008bef4;
    iVar4 = FUN_180090050(0);
    apuStack_80[0] = &UNK_18008bf11;
    lStack_50 = FUN_18008fbb0(uStack_28,iVar4 - iStack_24,uStack_40);
    if (lStack_50 != 0) {
      puStack_48 = &UNK_1807c422c;
      puStack_60 = &UNK_18008bf41;
      lStack_38 = lStack_50;
      lVar5 = FUN_180746640();
      puVar2 = puStack_48;
      lVar5 = -lVar5;
      *(undefined **)((longlong)apuStack_80 + lVar5) = &UNK_18008bf57;
      uVar6 = func_0x000180090170(puVar2,auStack_58 + lVar5);
      lVar3 = lStack_30;
      lVar1 = lStack_50;
      *(undefined **)((longlong)apuStack_80 + lVar5) = &UNK_18008bf6f;
      FUN_180001c38(lVar3,uVar6,lVar1);
    }
    lStack_10 = lStack_30;
  }
  return lStack_10;
}

