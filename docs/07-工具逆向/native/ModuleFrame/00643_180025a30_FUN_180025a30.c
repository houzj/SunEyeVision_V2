
/* WARNING: Removing unreachable block (ram,0x000180025b03) */
/* WARNING: Removing unreachable block (ram,0x000180025aac) */
/* WARNING: Removing unreachable block (ram,0x000180025acb) */
/* WARNING: Removing unreachable block (ram,0x000180025ad5) */
/* WARNING: Removing unreachable block (ram,0x000180025adb) */

undefined8 FUN_180025a30(longlong param_1,short *param_2)

{
  longlong lVar1;
  
  FUN_1800320d0(param_1 + 0x3d0,param_1 + 0x3b0);
  lVar1 = -1;
  do {
    lVar1 = lVar1 + 1;
  } while (param_2[lVar1] != 0);
  if ((lVar1 != 0) && (*param_2 == 0x5c)) {
    *(undefined8 *)(param_1 + 0x3b0) = *(undefined8 *)(param_1 + 0x3a8);
  }
  FUN_180023530();
  *(undefined8 *)(param_1 + 0x3b0) = *(undefined8 *)(*(longlong *)(param_1 + 0x3d8) + -8);
  *(longlong *)(param_1 + 0x3d8) = *(longlong *)(param_1 + 0x3d8) + -8;
  return 0;
}

