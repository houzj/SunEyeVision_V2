
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b47b0(longlong *param_1)

{
  longlong lVar1;
  longlong *plVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong *plVar8;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  longlong *plStack_60;
  longlong lStack_58;
  undefined8 uStack_50;
  undefined1 uStack_48;
  undefined7 uStack_47;
  undefined8 uStack_38;
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if (param_1 == (longlong *)0x0) goto code_r0x0001805b4a7c;
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar6 = FUN_18057a310();
    uStack_68 = 0xa9;
    FUN_18057a4b0(uVar6,2,&UNK_1807cf688,&UNK_1807cf730);
  }
  lVar1 = *param_1;
  plVar8 = param_1 + 4;
  plVar2 = (longlong *)param_1[1];
  lVar3 = param_1[3];
  if ((((lVar1 == 0) || (plVar2 == (longlong *)0x0)) || (param_1[2] == 0)) || (lVar3 == 0)) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_68 = 0xb3;
      FUN_18057a4b0(uVar6,4,&UNK_1807cae80,&UNK_1807cf730);
    }
    goto code_r0x0001805b4a7c;
  }
  iVar5 = FUN_180593130();
  if (iVar5 == 0) {
    lStack_58 = lVar3;
    EnterCriticalSection(lVar3);
    if ((uRam00000001808793f0 & 1) == 0) {
      uRam00000001808793f0 = uRam00000001808793f0 | 1;
      FUN_18057a640();
      FUN_180745c88(&UNK_18075e4f0);
    }
    uVar6 = func_0x000180577f10(plVar8);
    lVar7 = FUN_18057edd0(0x180879400,uVar6);
    *plVar2 = lVar7;
    if (lVar7 == 0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        if (0xf < (ulonglong)param_1[7]) {
          plVar8 = (longlong *)*plVar8;
        }
        uVar6 = FUN_18057a310();
        uStack_68 = 199;
        plStack_60 = plVar8;
        FUN_18057a4b0(uVar6,4,&UNK_1807cc900,&UNK_1807cf730);
      }
      iVar5 = -0x1ffffdff;
    }
    else {
      *(undefined1 *)(param_1 + 8) = 1;
      uStack_30 = 0xf;
      uStack_38 = 0;
      uStack_48 = 0;
      if (*plVar2 == 0) {
        iVar5 = -0x1fffffff;
code_r0x0001805b498b:
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar6 = FUN_18057a310();
          plStack_60 = (longlong *)&UNK_1807cf748;
          uStack_68 = 0xd1;
          FUN_18057a4b0(uVar6,4,&UNK_1807cc748,&UNK_1807cf730);
        }
      }
      else {
        iVar5 = FUN_1805bd890(lVar1,plVar2,&uStack_48);
        if (iVar5 != 0) goto code_r0x0001805b498b;
      }
      if (0xf < uStack_30) {
        __3_YAXPEAX_Z(CONCAT71(uStack_47,uStack_48));
      }
      uStack_48 = 0;
      uStack_38 = 0;
      uStack_30 = 0xf;
    }
    LeaveCriticalSection(lVar3);
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      plStack_60 = (longlong *)&UNK_1807cc8a8;
      uStack_68 = 0xbf;
      FUN_18057a4b0(uVar6,4,&UNK_1807cc748,&UNK_1807cf730);
    }
  }
  FUN_180596100(lVar1,iVar5);
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar6 = FUN_18057a310();
    uStack_68 = 0xd6;
    FUN_18057a4b0(uVar6,2,&UNK_1807cf660,&UNK_1807cf730);
  }
code_r0x0001805b4a7c:
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_88);
  return;
}

