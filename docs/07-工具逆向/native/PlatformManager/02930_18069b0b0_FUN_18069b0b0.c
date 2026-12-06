
bool FUN_18069b0b0(longlong param_1,uint param_2)

{
  int iVar1;
  int iVar2;
  
  if ((param_2 < 9) && ((0x1a8U >> (param_2 & 0x1f) & 1) != 0)) {
    return false;
  }
  iVar1 = *(int *)(param_1 + 0x40);
  iVar2 = FUN_18069afd0();
  return iVar1 <= iVar2;
}

