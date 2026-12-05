
undefined8 FUN_1806aece0(char *param_1,char *param_2,char param_3,int param_4)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  int iVar4;
  longlong lVar5;
  
  if ((param_1 == (char *)0x0) || (*param_1 == '\0')) {
    return 0;
  }
  if (param_3 == '\0') {
    do {
      if (*param_2 == '\0') goto code_r0x0001806aed60;
      if (*param_1 != *param_2) break;
      param_1 = param_1 + 1;
      param_2 = param_2 + 1;
    } while (*param_1 != '\0');
    cVar1 = *param_2;
  }
  else {
    lVar5 = (longlong)param_1 - (longlong)param_2;
    do {
      if (*param_2 == '\0') goto code_r0x0001806aed60;
      iVar4 = (int)param_2[lVar5];
      if ((param_4 != 1) || (iVar4 < 0x80)) {
        iVar4 = tolower(iVar4);
      }
      iVar2 = (int)*param_2;
      if ((param_4 != 1) || (iVar2 < 0x80)) {
        iVar2 = tolower(iVar2);
      }
    } while ((iVar4 == iVar2) && (param_2 = param_2 + 1, param_2[lVar5] != '\0'));
    cVar1 = *param_2;
  }
  if (cVar1 == '\0') {
code_r0x0001806aed60:
    uVar3 = 1;
  }
  else {
    uVar3 = 0;
  }
  return uVar3;
}

