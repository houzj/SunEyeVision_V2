
wchar_t * FUN_18014f3b0(char *param_1,undefined8 param_2,_Cvtvec *param_3)

{
  undefined1 auVar1 [16];
  int iVar2;
  __uint64 _Var3;
  wchar_t *pwVar4;
  longlong lVar5;
  ulonglong uVar6;
  size_t sVar7;
  longlong lVar8;
  size_t sVar10;
  char *pcVar11;
  wchar_t *pwVar12;
  mbstate_t local_res8 [2];
  undefined8 local_res10;
  mbstate_t local_res20 [2];
  longlong lVar9;
  
  lVar5 = 0;
  local_res8[0] = 0;
  lVar8 = -1;
  do {
    lVar9 = lVar8;
    lVar8 = lVar9 + 1;
  } while (param_1[lVar8] != '\0');
  sVar10 = lVar9 + 2;
  sVar7 = sVar10;
  local_res10 = param_2;
  pcVar11 = param_1;
  while ((sVar7 != 0 &&
         (iVar2 = _Mbrtowc((wchar_t *)&local_res10,pcVar11,sVar7,local_res8,param_3), 0 < iVar2))) {
    lVar5 = lVar5 + 1;
    pcVar11 = pcVar11 + iVar2;
    sVar7 = sVar7 - (longlong)iVar2;
  }
  uVar6 = lVar5 + 1;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = uVar6;
  _Var3 = SUB168(ZEXT816(2) * auVar1,0);
  if (SUB168(ZEXT816(2) * auVar1,8) != 0) {
    _Var3 = 0xffffffffffffffff;
  }
  pwVar4 = operator_new(_Var3);
  local_res20[0] = 0;
  pwVar12 = pwVar4;
  while ((uVar6 != 0 && (iVar2 = _Mbrtowc(pwVar12,param_1,sVar10,local_res20,param_3), 0 < iVar2)))
  {
    pwVar12 = pwVar12 + 1;
    param_1 = param_1 + iVar2;
    uVar6 = uVar6 - 1;
  }
  *pwVar12 = L'\0';
  return pwVar4;
}

