
undefined8 FUN_180067e30(longlong param_1,char *param_2)

{
  int iVar1;
  longlong lVar2;
  int iVar3;
  longlong lVar4;
  
  if (param_2 == (char *)0x0) {
    return 0xe0000001;
  }
  iVar3 = 0;
  do {
    if ((iVar3 == 0) || (iVar3 == 5)) {
      lVar4 = param_1 + 0x60;
    }
    else if ((iVar3 == 1) || (iVar3 == 6)) {
      lVar4 = param_1 + 0x428;
    }
    else if ((iVar3 == 3) || (iVar3 == 8)) {
      lVar4 = param_1 + 0x560;
    }
    else {
      lVar4 = param_1 + 0x4a8;
    }
    if (*param_2 == '\0') {
      lVar2 = 0;
    }
    else {
      lVar2 = -1;
      do {
        lVar2 = lVar2 + 1;
      } while (param_2[lVar2] != '\0');
    }
    iVar1 = FUN_1800209c0(lVar4 + 0x38,0,*(undefined8 *)(lVar4 + 0x48),param_2,lVar2);
    if (iVar1 == 0) {
      FUN_1800587e0();
    }
    iVar3 = iVar3 + 1;
  } while (iVar3 < 4);
  return 0;
}

