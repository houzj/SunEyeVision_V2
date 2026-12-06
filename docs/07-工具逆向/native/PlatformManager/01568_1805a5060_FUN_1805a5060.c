
/* WARNING: Removing unreachable block (ram,0x0001805a50ac) */

undefined8 * FUN_1805a5060(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  
  *param_1 = 0;
  param_1[1] = 0;
  puVar1 = (undefined8 *)FUN_1805a50c0(param_1,0,0);
  *param_1 = puVar1;
  FUN_1805a5110(param_1,*puVar1,*(undefined8 *)*param_2);
  return param_1;
}

