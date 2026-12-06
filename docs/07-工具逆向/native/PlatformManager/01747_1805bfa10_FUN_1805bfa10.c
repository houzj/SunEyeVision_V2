
/* WARNING: Removing unreachable block (ram,0x0001805bfa5c) */

undefined8 * FUN_1805bfa10(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  
  *param_1 = 0;
  param_1[1] = 0;
  puVar1 = (undefined8 *)FUN_1805a18b0(param_1,0,0);
  *param_1 = puVar1;
  FUN_1805bfa70(param_1,*puVar1,*(undefined8 *)*param_2);
  return param_1;
}

