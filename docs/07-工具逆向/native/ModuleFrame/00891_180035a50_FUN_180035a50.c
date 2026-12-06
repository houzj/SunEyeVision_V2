
void FUN_180035a50(undefined8 param_1,undefined8 *param_2,undefined8 *param_3)

{
  for (; param_2 != param_3; param_2 = param_2 + 0x12) {
    (**(code **)*param_2)(param_2,0);
  }
  return;
}

