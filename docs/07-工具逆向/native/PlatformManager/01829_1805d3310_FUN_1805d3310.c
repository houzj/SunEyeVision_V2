
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d3310(longlong param_1,undefined8 *param_2)

{
  char cVar1;
  int iVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined2 *puVar6;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  undefined8 uStack_88;
  undefined2 uStack_80;
  undefined6 uStack_7e;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined2 uStack_60;
  undefined6 uStack_5e;
  undefined8 uStack_50;
  ulonglong uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  FUN_180582c10(param_2,&UNK_1807c92c0,0);
  iVar2 = FUN_18058ca30(param_2);
  if (iVar2 == 0) {
    lVar3 = FUN_1805fb330(param_2,0x5c);
    if (lVar3 == -1) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18057a310();
        uStack_98 = 0x7d;
        FUN_18057a4b0(uVar4,4,&UNK_1807d52a0,&UNK_1807d52d0);
      }
    }
    else {
      puVar5 = (undefined8 *)FUN_1805818d0(param_2,&uStack_60,0,lVar3);
      if (param_2 != puVar5) {
        if (7 < (ulonglong)param_2[3]) {
          __3_YAXPEAX_Z(*param_2);
        }
        param_2[3] = 7;
        param_2[2] = 0;
        *(undefined2 *)param_2 = 0;
        FUN_180582320(param_2,puVar5);
      }
      if (7 < uStack_48) {
        __3_YAXPEAX_Z(CONCAT62(uStack_5e,uStack_60));
      }
      lVar3 = FUN_18058fe50(param_1 + 0x7d520,&UNK_1807d5290);
      uStack_68 = 7;
      uStack_70 = 0;
      uStack_80 = 0;
      if (lVar3 != -1) {
        puVar6 = (undefined2 *)FUN_1805818d0(param_1 + 0x7d520,&uStack_60,0,lVar3);
        if (&uStack_80 != puVar6) {
          if (7 < uStack_68) {
            __3_YAXPEAX_Z(CONCAT62(uStack_7e,uStack_80));
          }
          uStack_68 = 7;
          uStack_70 = 0;
          uStack_80 = 0;
          FUN_180582320(&uStack_80,puVar6);
        }
        if (7 < uStack_48) {
          __3_YAXPEAX_Z(CONCAT62(uStack_5e,uStack_60));
        }
      }
      uVar4 = FUN_180583420(auStack_40,param_2,&UNK_1807c92bc);
      puVar5 = (undefined8 *)FUN_180583610(&uStack_60,uVar4,&uStack_80);
      if (param_2 != puVar5) {
        if (7 < (ulonglong)param_2[3]) {
          __3_YAXPEAX_Z(*param_2);
        }
        param_2[3] = 7;
        param_2[2] = 0;
        *(undefined2 *)param_2 = 0;
        FUN_180582320(param_2,puVar5);
      }
      if (7 < uStack_48) {
        __3_YAXPEAX_Z(CONCAT62(uStack_5e,uStack_60));
      }
      uStack_48 = 7;
      uStack_50 = 0;
      uStack_60 = 0;
      if (7 < uStack_28) {
        __3_YAXPEAX_Z(auStack_40[0]);
      }
      if (7 < uStack_68) {
        __3_YAXPEAX_Z(CONCAT62(uStack_7e,uStack_80));
      }
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_b8);
  return;
}

