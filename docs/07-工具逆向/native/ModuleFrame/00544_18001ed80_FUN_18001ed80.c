
/* WARNING: Removing unreachable block (ram,0x00018001edcc) */

undefined8 * FUN_18001ed80(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  
  *param_1 = 0;
  param_1[1] = 0;
  puVar1 = (undefined8 *)FUN_18001f150(param_1,0,0);
  *param_1 = puVar1;
  FUN_18001f1b0(param_1,*puVar1,*(undefined8 *)*param_2);
  return param_1;
}

