
undefined8 * FUN_18059dd20(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  
  if (param_1 != param_2) {
    FUN_1805a2030(param_1,*(undefined8 *)*param_2,(undefined8 *)*param_2);
  }
  if (param_1 + 2 != param_2 + 2) {
    puVar1 = (undefined8 *)param_2[2];
    FUN_1805a2030(param_1 + 2,*puVar1,puVar1);
  }
  return param_1;
}

