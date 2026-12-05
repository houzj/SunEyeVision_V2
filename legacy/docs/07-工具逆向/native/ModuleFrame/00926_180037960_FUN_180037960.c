
void * FUN_180037960(void *param_1,longlong param_2,void *param_3)

{
  size_t _Size;
  
  _Size = (param_2 - (longlong)param_1 >> 3) * 8;
  memmove(param_3,param_1,_Size);
  return (void *)(_Size + (longlong)param_3);
}

