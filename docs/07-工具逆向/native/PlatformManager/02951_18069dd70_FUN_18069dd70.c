
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069dd70(undefined8 param_1,char *param_2,undefined4 *param_3)

{
  undefined8 *puVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong lVar7;
  undefined1 auStack_b8 [32];
  undefined4 *puStack_98;
  char *pcStack_90;
  undefined4 uStack_88;
  undefined8 *puStack_78;
  undefined8 *puStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  if (param_2 == (char *)0x0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_98 = (undefined4 *)CONCAT44(puStack_98._4_4_,0x8b);
      FUN_18057a4b0(uVar4,4,&UNK_1807ea388,&UNK_1807ea3a0);
    }
  }
  else {
    puStack_78 = (undefined8 *)0x0;
    puStack_70 = (undefined8 *)0x0;
    lVar7 = 0;
    uStack_68 = 0;
    uStack_40 = 0xf;
    uStack_48 = 0;
    uStack_58 = 0;
    if (*param_2 != '\0') {
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (param_2[lVar7] != '\0');
    }
    FUN_180577de0(&uStack_58,param_2,lVar7);
    FUN_18058cf50(&uStack_58,&UNK_1807cfcb0,&puStack_78);
    if (0xf < uStack_40) {
      __3_YAXPEAX_Z(CONCAT71(uStack_57,uStack_58));
    }
    puVar6 = puStack_70;
    puVar5 = puStack_78;
    if ((ulonglong)((longlong)puStack_70 - (longlong)puStack_78 >> 5) < 2) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        puStack_98 = (undefined4 *)CONCAT44(puStack_98._4_4_,0x93);
        FUN_18057a4b0(uVar4,4,&UNK_1807ea4a8,&UNK_1807ea3a0);
      }
    }
    else {
      puStack_98 = param_3;
      iVar3 = FUN_18069ce50(param_1);
      if (iVar3 == 0) {
        cVar2 = FUN_18057a5b0(2);
        puVar5 = puStack_78;
        puVar6 = puStack_70;
        if (cVar2 != '\0') {
          uVar4 = FUN_18057a310();
          uStack_88 = *param_3;
          puStack_98 = (undefined4 *)CONCAT44(puStack_98._4_4_,0xa1);
          pcStack_90 = param_2;
          FUN_18057a4b0(uVar4,2,&UNK_1807ea490,&UNK_1807ea3a0);
          puVar5 = puStack_78;
          puVar6 = puStack_70;
        }
      }
      else {
        cVar2 = FUN_18057a5b0(4);
        puVar5 = puStack_78;
        puVar6 = puStack_70;
        if (cVar2 != '\0') {
          uVar4 = FUN_18057a310();
          puStack_98 = (undefined4 *)CONCAT44(puStack_98._4_4_,0xa5);
          pcStack_90 = param_2;
          FUN_18057a4b0(uVar4,4,&UNK_1807ea4c8,&UNK_1807ea3a0);
          puVar5 = puStack_78;
          puVar6 = puStack_70;
        }
      }
    }
    puVar1 = puVar5;
    if (puVar5 != (undefined8 *)0x0) {
      for (; puVar1 != puVar6; puVar1 = puVar1 + 4) {
        if (0xf < (ulonglong)puVar1[3]) {
          __3_YAXPEAX_Z(*puVar1);
        }
        puVar1[3] = 0xf;
        puVar1[2] = 0;
        *(undefined1 *)puVar1 = 0;
      }
      __3_YAXPEAX_Z(puVar5);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_b8);
  return;
}

