
void FUN_180589030(char *param_1,longlong *param_2)

{
  longlong lVar1;
  
  if (*param_1 != '\0') {
    *(char *)*param_2 = *param_1;
    *param_2 = *param_2 + 1;
  }
  lVar1 = *param_2;
  memmove(lVar1,*(undefined8 *)(param_1 + 8),3);
  *param_2 = lVar1 + 3;
  return;
}

