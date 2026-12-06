
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e2910(undefined8 param_1,undefined8 param_2,char *param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  longlong *plVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  undefined *puStack_60;
  longlong *plStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined8 uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  lVar6 = 0;
  uStack_50 = 0;
  plVar5 = (longlong *)FUN_1805a1950(&plStack_58,0);
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  if (*param_3 != '\0') {
    lVar6 = -1;
    do {
      lVar6 = lVar6 + 1;
    } while (param_3[lVar6] != '\0');
  }
  plStack_58 = plVar5;
  FUN_180577de0(&uStack_40,param_3,lVar6);
  lVar6 = FUN_1805fbc20(&plStack_58,plVar5,plVar5[1],&uStack_40);
  uStack_50 = 1;
  plVar5[1] = lVar6;
  **(longlong **)(lVar6 + 8) = lVar6;
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
  }
  iVar4 = FUN_1805e8db0(param_1,&plStack_58);
  if (iVar4 == 0) {
    cVar3 = FUN_18057a5b0(0);
    if (cVar3 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_60 = (undefined *)((ulonglong)puStack_60 & 0xffffffff00000000);
      uStack_68 = 0x134e;
      FUN_18057a4b0(uVar7,0,&UNK_1807d8378,&UNK_1807d83a8);
    }
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_60 = &UNK_1807d8270;
      uStack_68 = 0x134c;
      FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807d83a8);
    }
  }
  plVar2 = plStack_58;
  plVar5 = (longlong *)*plStack_58;
  *plStack_58 = (longlong)plStack_58;
  plStack_58[1] = (longlong)plStack_58;
  while (plVar5 != plVar2) {
    plVar1 = (longlong *)*plVar5;
    if (0xf < (ulonglong)plVar5[5]) {
      __3_YAXPEAX_Z(plVar5[2]);
    }
    plVar5[5] = 0xf;
    plVar5[4] = 0;
    *(undefined1 *)(plVar5 + 2) = 0;
    __3_YAXPEAX_Z(plVar5);
    plVar5 = plVar1;
  }
  __3_YAXPEAX_Z(plVar2);
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

