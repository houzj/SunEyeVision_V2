
undefined8 FUN_180183920(longlong param_1,undefined8 *param_2)

{
  undefined8 *local_res8;
  longlong local_res10 [3];
  
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  local_res8 = param_2;
  FUN_180191ed0((longlong *)(param_1 + 0x178),local_res10,&local_res8);
  if (local_res10[0] == *(longlong *)(param_1 + 0x178)) {
    return 0;
  }
  return *(undefined8 *)(local_res10[0] + 0x18);
}

