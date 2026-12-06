
void FUN_18064c860(undefined8 *param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  char cVar2;
  
  cVar2 = FUN_18064b600(param_1,param_3 - param_2 >> 4);
  if (cVar2 != '\0') {
    uVar1 = FUN_18064e9a0(param_2,param_3,*param_1);
    param_1[1] = uVar1;
  }
  return;
}

