
void FUN_180188530(undefined8 *param_1)

{
  char cVar1;
  
  cVar1 = *(char *)(param_1 + 2);
  (*(code *)param_1[1])(param_1[3]);
  if (cVar1 != '\0') {
    (**(code **)*param_1)(param_1,1);
  }
  return;
}

