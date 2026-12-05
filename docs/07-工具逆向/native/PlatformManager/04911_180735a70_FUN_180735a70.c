
void FUN_180735a70(char *param_1,undefined4 *param_2,undefined8 param_3)

{
  char *pcVar1;
  char cVar2;
  
  *param_2 = 0x12345678;
  param_2[1] = 0x23456789;
  param_2[2] = 0x34567890;
  cVar2 = *param_1;
  while (cVar2 != '\0') {
    FUN_1807376b0(param_2,param_3,(int)cVar2);
    pcVar1 = param_1 + 1;
    param_1 = param_1 + 1;
    cVar2 = *pcVar1;
  }
  return;
}

