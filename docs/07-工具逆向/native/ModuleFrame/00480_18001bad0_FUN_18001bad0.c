
void FUN_18001bad0(longlong *param_1,longlong *param_2)

{
  void *_Dst;
  void *_Src;
  size_t _Size;
  
  if ((char)param_1[1] != '\0') {
    *(char *)*param_2 = (char)param_1[1];
    *param_2 = *param_2 + 1;
    *param_1 = *param_1 + -1;
  }
  _Dst = (void *)*param_2;
  _Src = *(void **)(param_1[2] + 8);
  _Size = (*(longlong *)(param_1[2] + 0x10) - (longlong)_Src) + (longlong)_Src;
  memmove(_Dst,_Src,_Size);
  *param_2 = _Size + (longlong)_Dst;
  return;
}

