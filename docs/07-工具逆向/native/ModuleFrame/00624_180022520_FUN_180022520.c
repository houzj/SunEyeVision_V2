
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180022520(undefined8 *param_1,undefined8 param_2)

{
  ulonglong *puVar1;
  wchar_t wVar2;
  undefined8 uVar3;
  undefined8 **ppuVar4;
  undefined8 **ppuVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  void *pvVar11;
  undefined8 *puVar12;
  wchar_t *pwVar13;
  longlong lVar14;
  undefined8 *puVar15;
  undefined1 auStack_268 [32];
  undefined8 *local_248 [2];
  undefined1 local_238 [528];
  ulonglong local_28;
  
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_268;
  FUN_180022780();
  FUN_180021200(param_1 + 3,param_2);
  puVar9 = (undefined8 *)FUN_180021b30(local_238);
  lVar14 = 4;
  puVar12 = param_1 + 0x2d;
  do {
    puVar15 = puVar12;
    puVar10 = puVar9;
    uVar3 = puVar10[1];
    *puVar15 = *puVar10;
    puVar15[1] = uVar3;
    uVar3 = puVar10[3];
    puVar15[2] = puVar10[2];
    puVar15[3] = uVar3;
    uVar3 = puVar10[5];
    puVar15[4] = puVar10[4];
    puVar15[5] = uVar3;
    uVar3 = puVar10[7];
    puVar15[6] = puVar10[6];
    puVar15[7] = uVar3;
    uVar3 = puVar10[9];
    puVar15[8] = puVar10[8];
    puVar15[9] = uVar3;
    uVar3 = puVar10[0xb];
    puVar15[10] = puVar10[10];
    puVar15[0xb] = uVar3;
    uVar3 = puVar10[0xd];
    puVar15[0xc] = puVar10[0xc];
    puVar15[0xd] = uVar3;
    uVar6 = *(undefined4 *)((longlong)puVar10 + 0x74);
    uVar7 = *(undefined4 *)(puVar10 + 0xf);
    uVar8 = *(undefined4 *)((longlong)puVar10 + 0x7c);
    *(undefined4 *)(puVar15 + 0xe) = *(undefined4 *)(puVar10 + 0xe);
    *(undefined4 *)((longlong)puVar15 + 0x74) = uVar6;
    *(undefined4 *)(puVar15 + 0xf) = uVar7;
    *(undefined4 *)((longlong)puVar15 + 0x7c) = uVar8;
    lVar14 = lVar14 + -1;
    puVar9 = puVar10 + 0x10;
    puVar12 = puVar15 + 0x10;
  } while (lVar14 != 0);
  uVar6 = *(undefined4 *)((longlong)puVar10 + 0x84);
  uVar7 = *(undefined4 *)(puVar10 + 0x11);
  uVar8 = *(undefined4 *)((longlong)puVar10 + 0x8c);
  uVar3 = *param_1;
  *(undefined4 *)(puVar15 + 0x10) = *(undefined4 *)(puVar10 + 0x10);
  *(undefined4 *)((longlong)puVar15 + 0x84) = uVar6;
  *(undefined4 *)(puVar15 + 0x11) = uVar7;
  *(undefined4 *)((longlong)puVar15 + 0x8c) = uVar8;
  FUN_180021bf0(param_1 + 0x2d,uVar3);
  FUN_180021560(param_1 + 3,0,*param_1);
  param_1[0x70] = param_1[0x6f];
  local_248[0] = (undefined8 *)CONCAT44(local_248[0]._4_4_,0xffffffff);
  FUN_180032010(param_1 + 0x6f,0x80,local_248);
  *(undefined4 *)param_1[0x6f] = 0xfffffffd;
  *(undefined4 *)(param_1[0x6f] + 4) = 0xfffffffe;
  FUN_180023650(param_1);
  pvVar11 = operator_new(0x7c);
  puVar9 = (undefined8 *)0x0;
  puVar12 = puVar9;
  if (pvVar11 != (void *)0x0) {
    puVar12 = (undefined8 *)FUN_180021f90(pvVar11);
  }
  pwVar13 = L"Root Entry";
  do {
    wVar2 = *pwVar13;
    pwVar13 = pwVar13 + 1;
    *(wchar_t *)((longlong)puVar12 + -0x18021da22 + (longlong)pwVar13) = wVar2;
  } while (wVar2 != L'\0');
  puVar1 = param_1 + 0x77;
  *(undefined1 *)((longlong)puVar12 + 0x42) = 5;
  ppuVar4 = (undefined8 **)param_1[0x78];
  local_248[0] = puVar12;
  if ((local_248 < ppuVar4) && (ppuVar5 = (undefined8 **)*puVar1, ppuVar5 <= local_248)) {
    if (ppuVar4 == (undefined8 **)param_1[0x79]) {
      FUN_180035110(puVar1);
    }
    if ((undefined8 *)param_1[0x78] != (undefined8 *)0x0) {
      *(undefined8 *)param_1[0x78] =
           *(undefined8 *)(*puVar1 + ((longlong)local_248 - (longlong)ppuVar5 >> 3) * 8);
    }
  }
  else {
    if (ppuVar4 == (undefined8 **)param_1[0x79]) {
      FUN_180035110(puVar1);
    }
    if ((undefined8 *)param_1[0x78] != (undefined8 *)0x0) {
      *(undefined8 *)param_1[0x78] = puVar12;
    }
  }
  param_1[0x78] = param_1[0x78] + 8;
  FUN_1800256e0(param_1);
  puVar12 = operator_new(0x30);
  if (puVar12 != (undefined8 *)0x0) {
    puVar12[3] = 0;
    puVar12[4] = 0;
    puVar12[5] = 0;
    puVar9 = puVar12;
  }
  param_1[0x75] = puVar9;
  *puVar9 = 0;
  *(undefined8 *)(param_1[0x75] + 8) = *(undefined8 *)*puVar1;
  *(undefined8 *)(param_1[0x75] + 0x10) = 0;
  param_1[0x76] = param_1[0x75];
  return CONCAT71((int7)((ulonglong)param_1[0x75] >> 8),1);
}

