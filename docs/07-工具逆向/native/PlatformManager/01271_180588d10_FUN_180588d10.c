
void FUN_180588d10(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  
  if ((char)param_1[1] != '\0') {
    *(char *)*param_2 = (char)param_1[1];
    *param_2 = *param_2 + 1;
    *param_1 = *param_1 + -1;
  }
  lVar1 = *param_2;
  lVar2 = *(longlong *)(param_1[2] + 8);
  lVar3 = (*(longlong *)(param_1[2] + 0x10) - lVar2) + lVar2;
  memmove(lVar1,lVar2,lVar3);
  *param_2 = lVar3 + lVar1;
  return;
}

