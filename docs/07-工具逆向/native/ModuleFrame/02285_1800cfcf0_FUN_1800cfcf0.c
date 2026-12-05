
/* WARNING: Removing unreachable block (ram,0x0001800cfd3c) */

undefined8 * FUN_1800cfcf0(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  
  *param_1 = 0;
  param_1[1] = 0;
  puVar1 = (undefined8 *)FUN_18009af20(param_1,0,0);
  *param_1 = puVar1;
  FUN_1800d18c0(param_1,*puVar1,*(undefined8 *)*param_2);
  return param_1;
}

