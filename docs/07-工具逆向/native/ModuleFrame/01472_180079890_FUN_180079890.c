
void FUN_180079890(undefined4 *param_1,undefined4 param_2)

{
  int *piVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined1 local_20 [8];
  longlong *local_18;
  
  if ((DAT_1802b3d60 & 1) == 0) {
    DAT_1802b3d60 = DAT_1802b3d60 | 1;
    FUN_18007cb00();
    atexit((_func_5014 *)&LAB_180203080);
  }
  plVar6 = (longlong *)FUN_18007d700(&DAT_1802b3d68,*param_1);
  if (plVar6[1] != 0) {
    uVar7 = FUN_18008e7e0(*(undefined8 *)(param_1 + 2));
    FUN_1800cbd70(uVar7,param_1[1]);
    puVar8 = (undefined8 *)*plVar6;
    puVar3 = (undefined8 *)*puVar8;
    while (puVar3 != puVar8) {
      switch(*(undefined4 *)(puVar3 + 8)) {
      case 1:
        FUN_180079a80(param_1);
        break;
      case 2:
        FUN_180079c20(param_1);
        break;
      case 3:
        FUN_180079f60(param_1);
        break;
      case 4:
        FUN_18007a0d0(param_1);
        break;
      case 5:
        FUN_18007a170(param_1);
        break;
      case 6:
        FUN_18007a210(param_1);
        break;
      case 7:
        FUN_180079dc0(param_1);
      }
      if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
        puVar4 = (undefined8 *)puVar3[2];
        if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
          cVar2 = *(char *)((longlong)*puVar4 + 0x19);
          puVar3 = puVar4;
          puVar4 = (undefined8 *)*puVar4;
          while (cVar2 == '\0') {
            cVar2 = *(char *)((longlong)*puVar4 + 0x19);
            puVar3 = puVar4;
            puVar4 = (undefined8 *)*puVar4;
          }
        }
        else {
          cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
          puVar5 = (undefined8 *)puVar3[1];
          puVar4 = puVar3;
          while ((puVar3 = puVar5, cVar2 == '\0' && (puVar4 == (undefined8 *)puVar3[2]))) {
            cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
            puVar5 = (undefined8 *)puVar3[1];
            puVar4 = puVar3;
          }
        }
      }
    }
    uVar7 = FUN_18008e7e0(*(undefined8 *)(param_1 + 2));
    FUN_1800cd350(uVar7,*param_1,param_1[1]);
    puVar8 = (undefined8 *)FUN_1800d3740(local_20);
    FUN_1800d3830(*puVar8,*param_1,param_1[1],*(undefined8 *)(param_1 + 2),param_2);
    if (local_18 != (longlong *)0x0) {
      LOCK();
      plVar6 = local_18 + 1;
      *(int *)plVar6 = (int)*plVar6 + -1;
      UNLOCK();
      if ((int)*plVar6 == 0) {
        (**(code **)*local_18)(local_18);
        LOCK();
        piVar1 = (int *)((longlong)local_18 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_18 + 8))(local_18);
        }
      }
    }
  }
  return;
}

