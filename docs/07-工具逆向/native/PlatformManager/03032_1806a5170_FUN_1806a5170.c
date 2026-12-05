
/* WARNING: Removing unreachable block (ram,0x0001806a5212) */
/* WARNING: Removing unreachable block (ram,0x0001806a5218) */
/* WARNING: Removing unreachable block (ram,0x0001806a5226) */

undefined8 * FUN_1806a5170(longlong param_1,undefined8 *param_2,int param_3)

{
  int *piVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined8 auStack_18 [2];
  
  lVar2 = param_1 + 0x2b0;
  if (lVar2 != 0) {
    EnterCriticalSection(lVar2);
  }
  *param_2 = 0;
  param_2[1] = 0;
  if (param_3 == 0x19) {
    uVar3 = *(undefined8 *)(param_1 + 0x2d8);
    if (*(longlong *)(param_1 + 0x2e0) != 0) {
      LOCK();
      piVar1 = (int *)(*(longlong *)(param_1 + 0x2e0) + 8);
      *piVar1 = *piVar1 + 1;
      UNLOCK();
    }
    FUN_180583d90(param_2,uVar3);
  }
  else if (param_3 == 0x1a) {
    uVar3 = *(undefined8 *)(param_1 + 0x2e8);
    if (*(longlong *)(param_1 + 0x2f0) != 0) {
      LOCK();
      piVar1 = (int *)(*(longlong *)(param_1 + 0x2f0) + 8);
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

