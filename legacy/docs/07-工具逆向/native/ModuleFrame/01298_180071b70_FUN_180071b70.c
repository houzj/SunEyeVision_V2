
bool FUN_180071b70(longlong param_1,char *param_2)

{
  int iVar1;
  longlong lVar2;
  
  lVar2 = 0;
  if (*param_2 != '\0') {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (param_2[lVar2] != '\0');
  }
  iVar1 = FUN_1800209c0(param_1,0,*(undefined8 *)(param_1 + 0x10),param_2,lVar2);
  return iVar1 == 0;
}

