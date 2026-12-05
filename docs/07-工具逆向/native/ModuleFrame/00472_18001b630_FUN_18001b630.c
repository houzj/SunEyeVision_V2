
void FUN_18001b630(char *param_1,longlong *param_2)

{
  void *_Dst;
  
  if (*param_1 != '\0') {
    *(char *)*param_2 = *param_1;
    *param_2 = *param_2 + 1;
  }
  _Dst = (void *)*param_2;
  memmove(_Dst,*(void **)(param_1 + 8),3);
  *param_2 = (longlong)_Dst + 3;
  return;
}

