
undefined4 FUN_180012e60(void)

{
  int iVar1;
  int *piVar2;
  int iVar3;
  
  iVar1 = func_0x00018000f2e4();
  iVar3 = 0;
  piVar2 = (int *)&UNK_180778168;
  do {
    if (iVar1 == *piVar2) {
      return *(undefined4 *)(&UNK_18077816c + (longlong)iVar3 * 8);
    }
    piVar2 = piVar2 + 2;
    iVar3 = iVar3 + 1;
  } while ((longlong)piVar2 < 0x180778180);
  return 1;
}

