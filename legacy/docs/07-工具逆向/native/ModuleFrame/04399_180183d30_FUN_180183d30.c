
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_180183d30(longlong param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 uVar1;
  undefined8 *local_res8;
  longlong local_res18 [2];
  
  if (0xf < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  local_res8 = param_3;
  FUN_180191ed0((longlong *)(param_1 + 0x138),local_res18,&local_res8);
  uVar1 = uRam00000001802b1590;
  if ((local_res18[0] != *(longlong *)(param_1 + 0x138)) &&
     ((undefined8 *)(local_res18[0] + 0x18) != (undefined8 *)0x0)) {
    uVar1 = *(undefined8 *)(local_res18[0] + 0x20);
    *param_2 = *(undefined8 *)(local_res18[0] + 0x18);
    param_2[1] = uVar1;
    return param_2;
  }
  *param_2 = _DAT_1802b1588;
  param_2[1] = uVar1;
  return param_2;
}

