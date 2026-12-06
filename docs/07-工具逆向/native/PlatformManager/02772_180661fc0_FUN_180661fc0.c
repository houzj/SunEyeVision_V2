
/* WARNING: Removing unreachable block (ram,0x00018066203b) */
/* WARNING: Removing unreachable block (ram,0x000180662041) */
/* WARNING: Removing unreachable block (ram,0x00018066204f) */

undefined8 * FUN_180661fc0(longlong param_1,undefined8 *param_2,int param_3)

{
  int *piVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined8 auStack_18 [2];
  
  lVar2 = param_1 + 0x250;
  if (lVar2 != 0) {
    EnterCriticalSection(lVar2);
  }
  *param_2 = 0;
  param_2[1] = 0;
  if (param_3 == 0x19) {
    uVar3 = *(undefined8 *)(param_1 + 0x278);
    if (*(longlong *)(param_1 + 0x280) != 0) {
      LOCK();
      piVar1 = (int *)(*(longlong *)(param_1 + 0x280) + 8);
      *piVar1 = *piVar1 + 1;
      UNLOCK();
    }
    FUN_180583d90(param_2,uVar3);
  }
  else if (param_2 != auStack_18) {
    param_2[1] = 0;
    *param_2 = 0;
  }
  if (lVar2 != 0) {
    LeaveCriticalSection(lVar2);
  }
  return param_2;
}

