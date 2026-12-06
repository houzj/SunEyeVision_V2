
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180151370(int *param_1,wchar_t *param_2,char param_3)

{
  wchar_t *pwVar1;
  FILE *pFVar2;
  undefined8 uVar3;
  int *piVar4;
  wchar_t *_Filename;
  wchar_t *_Mode;
  short *psVar5;
  uint uVar6;
  ulonglong uVar8;
  undefined1 auStack_108 [32];
  undefined8 local_e8;
  wchar_t local_e0;
  undefined6 uStack_de;
  undefined8 local_d0;
  ulonglong local_c8;
  undefined1 local_c0 [56];
  undefined1 local_88 [32];
  undefined1 local_68 [32];
  ulonglong local_48;
  ulonglong uVar7;
  
  local_e8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  if (*(FILE **)(param_1 + 2) != (FILE *)0x0) {
    fclose(*(FILE **)(param_1 + 2));
    param_1[2] = 0;
    param_1[3] = 0;
  }
  psVar5 = (short *)&DAT_1802399f8;
  if (param_3 != '\0') {
    psVar5 = &DAT_18021eed8;
  }
  pwVar1 = (wchar_t *)(param_1 + 4);
  if (pwVar1 != param_2) {
    FUN_18003efa0(pwVar1,param_2,0,0xffffffffffffffff);
  }
  uVar7 = 0;
  if (0 < *param_1) {
    do {
      local_c8 = 7;
      local_d0 = 0;
      local_e0 = L'\0';
      uVar8 = 0;
      if (*psVar5 != 0) {
        uVar8 = 0xffffffffffffffff;
        do {
          uVar8 = uVar8 + 1;
        } while (psVar5[uVar8] != 0);
      }
      FUN_18003f2e0(&local_e0,psVar5,uVar8);
      _Mode = &local_e0;
      if (7 < local_c8) {
        _Mode = (wchar_t *)CONCAT62(uStack_de,local_e0);
      }
      _Filename = param_2;
      if (7 < *(ulonglong *)(param_2 + 0xc)) {
        _Filename = *(wchar_t **)param_2;
      }
      pFVar2 = _wfsopen(_Filename,_Mode,0x40);
      *(FILE **)(param_1 + 2) = pFVar2;
      if (7 < local_c8) {
        operator_delete((void *)CONCAT62(uStack_de,local_e0));
      }
      if (pFVar2 != (FILE *)0x0) {
        return;
      }
      Sleep(param_1[1]);
      uVar6 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar6;
    } while ((int)uVar6 < *param_1);
  }
  uVar3 = FUN_180151220(&local_e0,pwVar1);
  uVar3 = FUN_180150750(local_88,"Failed opening file ",uVar3);
  uVar3 = FUN_18001f730(local_68,uVar3," for writing");
  piVar4 = _errno();
  FUN_180157f70(local_c0,uVar3,*piVar4);
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_c0,(ThrowInfo *)&DAT_1802a03d8);
}

