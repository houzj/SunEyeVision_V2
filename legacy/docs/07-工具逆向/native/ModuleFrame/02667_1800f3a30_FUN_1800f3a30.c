
undefined4 * FUN_1800f3a30(undefined4 *param_1,undefined4 *param_2,undefined4 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 *puVar3;
  longlong lVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong *plVar7;
  undefined4 *puVar8;
  
  if (param_1 != param_2) {
    plVar7 = (longlong *)(param_3 + 4);
    puVar8 = param_1 + 1;
    do {
      if (param_3 != (undefined4 *)0x0) {
        *param_3 = puVar8[-1];
        *(undefined4 *)((longlong)plVar7 + -0xc) = *puVar8;
        plVar7[-1] = 0;
        *plVar7 = 0;
        lVar4 = *(longlong *)(puVar8 + 3);
        lVar5 = *(longlong *)(puVar8 + 1);
        if (lVar4 != 0) {
          LOCK();
          *(int *)(lVar4 + 8) = *(int *)(lVar4 + 8) + 1;
          UNLOCK();
          plVar6 = (longlong *)*plVar7;
          if (plVar6 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar6 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar6)(plVar6);
              LOCK();
              piVar2 = (int *)((longlong)plVar6 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar6 + 8))(plVar6);
              }
            }
          }
        }
        *plVar7 = lVar4;
        plVar7[-1] = lVar5;
      }
      param_3 = param_3 + 6;
      plVar7 = plVar7 + 3;
      puVar3 = puVar8 + 5;
      puVar8 = puVar8 + 6;
    } while (puVar3 != param_2);
  }
  return param_3;
}

