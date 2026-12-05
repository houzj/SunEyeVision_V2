
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1805d2de0(undefined8 param_1,undefined8 param_2,longlong param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined1 uVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  undefined4 uVar9;
  undefined1 auStack_108 [32];
  undefined4 *puStack_e8;
  int iStack_e0;
  int iStack_d8;
  undefined4 uStack_c8;
  undefined1 auStack_c4 [132];
  undefined *puStack_40;
  ulonglong uStack_28;
  
  if (param_3 == 0) {
    puStack_40 = &UNK_1805d2df2;
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      puStack_40 = &UNK_1805d2dfb;
      uVar8 = FUN_18057a310();
      puStack_40 = &UNK_1805d2e1e;
      FUN_18057a4b0(uVar8,4,&UNK_1807d5260,&UNK_1807d5278);
    }
    return 0xe0000001;
  }
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  iStack_d8 = 0;
  uStack_c8 = 0;
  uVar9 = func_0x000180746610(auStack_c4,0,0x98);
  puStack_e8 = &uStack_c8;
  iVar7 = FUN_1806622c0(uVar9,param_1);
  if (iVar7 != 0) goto code_r0x0001805d54f9;
  if (iStack_d8 - 0xbd4U < 0x74) {
    uVar3 = (&UNK_1805d5564)[(int)(iStack_d8 - 0xbd4U)];
    switch(iStack_d8) {
    case 0xbd4:
      FUN_1805da950(param_3,param_1);
      break;
    case 0xbd5:
      FUN_1805e50e0(uVar3,param_1);
      break;
    default:
      goto code_r0x0001805d5397;
    case 0xbd7:
      FUN_1805e59e0(uVar3,param_1);
      break;
    case 0xbd8:
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar8 = FUN_18057a310();
        puStack_e8 = (undefined4 *)CONCAT44(puStack_e8._4_4_,0x35e);
        FUN_18057a4b0(uVar8,4,&UNK_1807d58d0,&UNK_1807d5848);
      }
      break;
    case 0xbdf:
      FUN_1805e6200(uVar3,param_1);
      break;
    case 0xbe0:
      FUN_1805e6330(uVar3,param_1);
      break;
    case 0xbe1:
      FUN_1805e6460(uVar3,param_1);
      break;
    case 0xbe2:
      FUN_1805e65a0(uVar3,param_1);
      break;
    case 0xbe6:
      FUN_1805e6d30(uVar3,param_1);
      break;
    case 0xbf2:
      FUN_1805e9ac0(param_3,param_1);
      break;
    case 0xc0c:
      FUN_1805ee530(uVar3,param_1);
      break;
    case 0xc0d:
      FUN_1805ee670(uVar3,param_1);
      break;
    case 0xc1b:
      FUN_1805efdd0(uVar3,param_1);
      break;
    case 0xc1c:
      FUN_1805eff10(uVar3,param_1);
      break;
    case 0xc28:
      FUN_1805f3830(param_3,param_1);
      break;
    case 0xc3b:
      FUN_1805f6e50(uVar3,0x810,param_1);
      break;
    case 0xc47:
      FUN_1805f6e50(uVar3,0x811,param_1);
    }
  }
  else {
code_r0x0001805d5397:
    if ((uRam00000001808793b0 & 1) == 0) {
      uRam00000001808793b0 = uRam00000001808793b0 | 1;
      uRam0000000180879360 = 1;
      lRam0000000180879368 = 0;
      plRam0000000180879370 = (longlong *)0x0;
      uRam0000000180879378 = 0;
      uRam0000000180879380 = 0;
      uRam0000000180879388 = 0;
      uRam0000000180879390 = 0;
      uRam0000000180879398 = 0;
      uRam00000001808793a0 = 0;
      FUN_180745c88(&UNK_18075e4e0);
    }
    plVar5 = plRam0000000180879370;
    lVar4 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
    }
    else {
      iVar7 = *(int *)(lVar4 + 0x40);
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
      if (iVar7 < 4) {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        iStack_e0 = iStack_d8;
        puStack_e8 = (undefined4 *)CONCAT44(puStack_e8._4_4_,0x3b5);
        FUN_18057a4b0(0x180879360,3,&UNK_1807d5870,&UNK_1807d5848);
      }
    }
  }
code_r0x0001805d54f9:
  uVar8 = FUN_180745b60(uStack_28 ^ (ulonglong)auStack_108);
  return uVar8;
}

