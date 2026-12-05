
/* WARNING: Removing unreachable block (ram,0x000180069e43) */
/* WARNING: Removing unreachable block (ram,0x000180069e48) */
/* WARNING: Removing unreachable block (ram,0x000180069e50) */
/* WARNING: Removing unreachable block (ram,0x000180069e59) */
/* WARNING: Removing unreachable block (ram,0x000180069e7e) */
/* WARNING: Removing unreachable block (ram,0x000180069e88) */
/* WARNING: Removing unreachable block (ram,0x000180069e8e) */
/* WARNING: Removing unreachable block (ram,0x000180069e9b) */
/* WARNING: Removing unreachable block (ram,0x000180069e63) */
/* WARNING: Removing unreachable block (ram,0x000180069e70) */
/* WARNING: Removing unreachable block (ram,0x000180069e7c) */
/* WARNING: Removing unreachable block (ram,0x000180069e9e) */
/* WARNING: Removing unreachable block (ram,0x000180069b90) */
/* WARNING: Removing unreachable block (ram,0x000180069bd0) */
/* WARNING: Removing unreachable block (ram,0x000180069bde) */
/* WARNING: Removing unreachable block (ram,0x000180069bf9) */
/* WARNING: Removing unreachable block (ram,0x000180069c1a) */
/* WARNING: Removing unreachable block (ram,0x000180069c25) */
/* WARNING: Removing unreachable block (ram,0x000180069c2e) */
/* WARNING: Removing unreachable block (ram,0x000180069c31) */
/* WARNING: Removing unreachable block (ram,0x000180069c3b) */
/* WARNING: Removing unreachable block (ram,0x000180069c56) */
/* WARNING: Removing unreachable block (ram,0x000180069da9) */
/* WARNING: Removing unreachable block (ram,0x000180069c70) */
/* WARNING: Removing unreachable block (ram,0x000180069c75) */
/* WARNING: Removing unreachable block (ram,0x000180069c92) */
/* WARNING: Removing unreachable block (ram,0x000180069d68) */
/* WARNING: Removing unreachable block (ram,0x000180069d74) */
/* WARNING: Removing unreachable block (ram,0x000180069d80) */
/* WARNING: Removing unreachable block (ram,0x000180069d98) */
/* WARNING: Removing unreachable block (ram,0x000180069dac) */
/* WARNING: Removing unreachable block (ram,0x000180069db5) */
/* WARNING: Removing unreachable block (ram,0x000180069dc1) */
/* WARNING: Removing unreachable block (ram,0x000180069dd9) */
/* WARNING: Removing unreachable block (ram,0x000180069c9c) */
/* WARNING: Removing unreachable block (ram,0x000180069ca5) */
/* WARNING: Removing unreachable block (ram,0x000180069cb1) */
/* WARNING: Removing unreachable block (ram,0x000180069cc9) */
/* WARNING: Removing unreachable block (ram,0x000180069cd3) */
/* WARNING: Removing unreachable block (ram,0x000180069cd7) */
/* WARNING: Removing unreachable block (ram,0x000180069ce0) */
/* WARNING: Removing unreachable block (ram,0x000180069cec) */
/* WARNING: Removing unreachable block (ram,0x000180069d04) */
/* WARNING: Removing unreachable block (ram,0x000180069d0e) */
/* WARNING: Removing unreachable block (ram,0x000180069d14) */
/* WARNING: Removing unreachable block (ram,0x000180069d3e) */
/* WARNING: Removing unreachable block (ram,0x000180069d48) */
/* WARNING: Removing unreachable block (ram,0x000180069d4e) */
/* WARNING: Removing unreachable block (ram,0x000180069d5b) */
/* WARNING: Removing unreachable block (ram,0x000180069d1e) */
/* WARNING: Removing unreachable block (ram,0x000180069d2a) */
/* WARNING: Removing unreachable block (ram,0x000180069d30) */
/* WARNING: Removing unreachable block (ram,0x000180069d3c) */
/* WARNING: Removing unreachable block (ram,0x000180069d5e) */
/* WARNING: Removing unreachable block (ram,0x000180069da4) */
/* WARNING: Removing unreachable block (ram,0x000180069de3) */
/* WARNING: Removing unreachable block (ram,0x000180069d63) */
/* WARNING: Removing unreachable block (ram,0x000180069de7) */
/* WARNING: Removing unreachable block (ram,0x000180069e00) */
/* WARNING: Removing unreachable block (ram,0x000180069e22) */
/* WARNING: Removing unreachable block (ram,0x000180069e26) */

undefined8
FUN_180069b00(undefined8 param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  undefined8 uVar5;
  longlong local_40;
  longlong *local_38;
  
  uVar5 = 0xfffffffffffffffe;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010ab20(&DAT_1802b2890,&local_40,param_2,param_4,uVar5);
  plVar4 = local_38;
  if (local_38 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_38 + 1;
    lVar3 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar3 == 1) {
      (**(code **)*local_38)(local_38);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_38 + 8))();
      }
    }
  }
  return 1;
}

