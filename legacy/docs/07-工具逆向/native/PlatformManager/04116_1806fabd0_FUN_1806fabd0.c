
/* WARNING: Possible PIC construction at 0x0001806fac17: Changing call to branch */

void FUN_1806fabd0(longlong *param_1)

{
  undefined8 *puVar1;
  
  switch((int)param_1[1]) {
  case 1:
  case 2:
  case 3:
  case 4:
  case 5:
  case 6:
  case 7:
  case 8:
    puVar1 = (undefined8 *)*param_1;
    break;
  case 9:
    puVar1 = (undefined8 *)*param_1;
    if (puVar1 == (undefined8 *)0x0) {
      return;
    }
    if ((ulonglong)puVar1[3] < 0x10) {
      puVar1[3] = 0xf;
      puVar1[2] = 0;
      *(undefined1 *)puVar1 = 0;
    }
    else {
      puVar1 = (undefined8 *)*puVar1;
    }
    break;
  case 10:
    puVar1 = (undefined8 *)*param_1;
    if (puVar1 != (undefined8 *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x0001806fac5e. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (**(code **)*puVar1)(puVar1,1);
      return;
    }
  default:
    return;
  }
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(puVar1);
  return;
}

