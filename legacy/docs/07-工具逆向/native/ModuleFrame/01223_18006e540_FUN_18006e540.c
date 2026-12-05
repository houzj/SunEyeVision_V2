
/* WARNING: Removing unreachable block (ram,0x00018006e58c) */

undefined8 * FUN_18006e540(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  
  *param_1 = 0;
  param_1[1] = 0;
  puVar1 = (undefined8 *)FUN_18001f150(param_1,0,0);
  *param_1 = puVar1;
  FUN_180071e70(param_1,*puVar1,*(undefined8 *)*param_2);
  return param_1;
}

