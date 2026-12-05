
int * FUN_180001900(undefined8 param_1,int *param_2,int param_3)

{
  char *pcVar1;
  undefined **ppuVar2;
  
  pcVar1 = std::_Syserror_map(param_3);
  *param_2 = param_3;
  ppuVar2 = &PTR_vftable_1802a66d8;
  if (pcVar1 == (char *)0x0) {
    ppuVar2 = &PTR_vftable_1802a66c8;
  }
  *(undefined ***)(param_2 + 2) = ppuVar2;
  return param_2;
}

