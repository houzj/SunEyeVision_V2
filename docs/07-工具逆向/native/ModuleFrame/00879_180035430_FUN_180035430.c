
void FUN_180035430(undefined8 *param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  char cVar2;
  
  cVar2 = FUN_180035470(param_1,1);
  if (cVar2 != '\0') {
    puVar1 = (undefined8 *)*param_1;
    *puVar1 = *param_3;
    param_1[1] = puVar1 + 1;
  }
  return;
}

