
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ab460(undefined8 *param_1,longlong param_2)

{
  short sVar1;
  undefined1 auVar2 [16];
  bool bVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  short *psVar7;
  short *psVar8;
  short *psVar9;
  undefined1 auStack_2d8 [32];
  short *psStack_2b8;
  int iStack_2b0;
  undefined1 uStack_2a8;
  short *psStack_2a0;
  undefined8 *puStack_298;
  undefined4 uStack_290;
  undefined8 uStack_288;
  undefined2 uStack_280;
  undefined6 uStack_27e;
  longlong lStack_270;
  ulonglong uStack_268;
  undefined2 uStack_260;
  undefined8 uStack_250;
  undefined8 uStack_248;
  short sStack_238;
  undefined1 auStack_236 [510];
  ulonglong uStack_38;
  
  uStack_288 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_2d8;
  psVar9 = (short *)0x0;
  uStack_290 = 0;
  puStack_298 = param_1;
  if (param_2 == 0) {
    param_1[3] = 7;
    param_1[2] = 0;
    *(undefined2 *)param_1 = 0;
    FUN_180582c10(param_1,&UNK_1807c92c0,0);
    goto code_r0x0001806ab6e5;
  }
  uStack_248 = 7;
  uStack_250 = 0;
  uStack_260 = 0;
  psStack_2a0 = (short *)0x0;
  uStack_268 = 7;
  lStack_270 = 0;
  uStack_280 = 0;
  FUN_180582c10(&uStack_280,&UNK_1807c92c0,0);
  sStack_238 = 0;
  func_0x000180746610(auStack_236,0,0x1fe);
  bVar3 = false;
  uStack_2a8 = 0;
  iStack_2b0 = 0;
  psStack_2b8 = (short *)0x0;
  psVar8 = (short *)0xffffffffffffffff;
  iVar5 = MultiByteToWideChar(0xfde9,0,param_2,0xffffffff);
  if (iVar5 < 1) {
    cVar4 = FUN_18057a5b0(4);
    psVar7 = psVar9;
    if (cVar4 != '\0') {
      iVar5 = GetLastError();
      uVar6 = FUN_18057a310();
      psStack_2b8 = (short *)CONCAT44(psStack_2b8._4_4_,0xdd);
      iStack_2b0 = iVar5;
code_r0x0001806ab594:
      FUN_18057a4b0(uVar6,4,&UNK_1807ec5d0,&UNK_1807ec578);
    }
  }
  else {
    if (iVar5 < 0x101) {
      psVar7 = &sStack_238;
    }
    else {
      auVar2._8_8_ = 0;
      auVar2._0_8_ = (longlong)iVar5;
      uVar6 = SUB168(ZEXT816(2) * auVar2,0);
      if (SUB168(ZEXT816(2) * auVar2,8) != 0) {
        uVar6 = 0xffffffffffffffff;
      }
      psVar7 = (short *)func_0x000180745af4(uVar6);
      bVar3 = true;
      uStack_2a8 = 1;
    }
    psStack_2b8 = psVar7;
    iStack_2b0 = iVar5;
    psStack_2a0 = psVar7;
    iVar5 = MultiByteToWideChar(0xfde9,0,param_2,0xffffffff);
    if (iVar5 < 1) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        iVar5 = GetLastError();
        uVar6 = FUN_18057a310();
        psStack_2b8 = (short *)CONCAT44(psStack_2b8._4_4_,0xef);
        iStack_2b0 = iVar5;
        goto code_r0x0001806ab594;
      }
    }
    else {
      sVar1 = *psVar7;
      while (sVar1 != 0) {
        psVar8 = (short *)((longlong)psVar8 + 1);
        psVar9 = psVar8;
        sVar1 = psVar7[(longlong)psVar8];
      }
      FUN_180582c10(&uStack_280,psVar7,psVar9);
    }
  }
  if ((bVar3) && (psVar7 != (short *)0x0)) {
    ___V_YAXPEAX_Z(psVar7);
  }
  param_1[3] = 7;
  param_1[2] = 0;
  *(undefined2 *)param_1 = 0;
  if (uStack_268 < 8) {
    if (lStack_270 + 1 != 0) {
      memmove(param_1,&uStack_280,(lStack_270 + 1) * 2);
    }
  }
  else {
    *param_1 = CONCAT62(uStack_27e,uStack_280);
  }
  param_1[2] = lStack_270;
  param_1[3] = uStack_268;
code_r0x0001806ab6e5:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_2d8);
  return;
}

