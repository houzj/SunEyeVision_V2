
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806546a0(longlong param_1,char *param_2)

{
  longlong lVar1;
  code *pcVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong *plVar7;
  longlong lVar8;
  longlong *plVar9;
  undefined1 auStack_88 [32];
  longlong lStack_68;
  char *pcStack_60;
  longlong lStack_58;
  undefined8 uStack_50;
  undefined1 uStack_48;
  undefined7 uStack_47;
  undefined8 uStack_38;
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if (param_2 == (char *)0x0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      lStack_68 = CONCAT44(lStack_68._4_4_,0x14e);
      FUN_18057a4b0(uVar5,4,&UNK_1807e5ee0,&UNK_1807e5eb8);
    }
  }
  else {
    lVar1 = param_1 + 0x178;
    lStack_58 = lVar1;
    if (lVar1 != 0) {
      EnterCriticalSection(lVar1);
    }
    plVar9 = (longlong *)(param_1 + 0x168);
    plVar7 = *(longlong **)*plVar9;
    lVar8 = 0;
    if (plVar7 != (longlong *)*plVar9) {
      do {
        lStack_68 = lVar8;
        if (*param_2 != '\0') {
          lStack_68 = -1;
          do {
            lStack_68 = lStack_68 + 1;
          } while (param_2[lStack_68] != '\0');
        }
        iVar4 = FUN_180596610(plVar7 + 2,0,plVar7[4],param_2);
        if (iVar4 == 0) {
          cVar3 = FUN_18057a5b0(1);
          if (cVar3 != '\0') {
            uVar5 = FUN_18057a310();
            lStack_68 = CONCAT44(lStack_68._4_4_,0x157);
            pcStack_60 = param_2;
            FUN_18057a4b0(uVar5,1,&UNK_1807e5f18,&UNK_1807e5eb8);
          }
          goto code_r0x0001806548f0;
        }
        plVar7 = (longlong *)*plVar7;
      } while (plVar7 != (longlong *)*plVar9);
    }
    cVar3 = FUN_18057a5b0(1);
    if (cVar3 != '\0') {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        uRam0000000180879368 = 0;
        uRam0000000180879370 = 0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      lStack_68 = CONCAT44(lStack_68._4_4_,0x15b);
      pcStack_60 = param_2;
      FUN_18057a4b0(0x180879360,1,&UNK_1807e5dd0,&UNK_1807e5eb8);
    }
    uStack_30 = 0xf;
    uStack_38 = 0;
    uStack_48 = 0;
    if (*param_2 != '\0') {
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (param_2[lVar8] != '\0');
    }
    FUN_180577de0(&uStack_48,param_2,lVar8);
    lVar8 = *plVar9;
    lVar6 = FUN_1805fbc20(plVar9,lVar8,*(undefined8 *)(lVar8 + 8),&uStack_48);
    if (*(longlong *)(param_1 + 0x170) == 0x555555555555554) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
      pcVar2 = (code *)swi(3);
      (*pcVar2)();
      return;
    }
    *(longlong *)(param_1 + 0x170) = *(longlong *)(param_1 + 0x170) + 1;
    *(longlong *)(lVar8 + 8) = lVar6;
    **(longlong **)(lVar6 + 8) = lVar6;
    if (0xf < uStack_30) {
      __3_YAXPEAX_Z(CONCAT71(uStack_47,uStack_48));
    }
code_r0x0001806548f0:
    if (lVar1 != 0) {
      LeaveCriticalSection(lVar1);
    }
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_88);
  return;
}

