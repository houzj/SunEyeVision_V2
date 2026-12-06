
undefined8 FUN_18069d790(longlong *param_1,int param_2,int param_3,longlong *param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  char cVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined8 uVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong *plStack_60;
  undefined8 uStack_58;
  longlong *plStack_50;
  longlong *plStack_48;
  longlong *plStack_40;
  undefined8 uStack_38;
  
  FUN_18058c540(param_4);
  uVar10 = 0;
  plStack_60 = (longlong *)0x0;
  uStack_58 = 0;
  plStack_60 = (longlong *)FUN_1805a18b0();
  if (param_2 == 1) {
    uStack_38 = 0;
    plStack_40 = (longlong *)FUN_18058c5d0();
    uVar8 = (**(code **)(*param_1 + 0x28))(param_1);
    FUN_180699da0(uVar8,&plStack_40);
    plVar12 = plStack_40;
    for (plVar11 = (longlong *)*plStack_40; plVar11 != plVar12; plVar11 = (longlong *)*plVar11) {
      iVar3 = *(int *)(plVar11[2] + 0x1ac);
      if ((iVar3 == -1) || (param_3 == iVar3)) {
        lVar4 = *param_4;
        lVar9 = FUN_1805a39d0(iVar3,lVar4,*(undefined8 *)(lVar4 + 8));
        if (param_4[1] == 0x7fffffffffffffe) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          break;
        }
        param_4[1] = param_4[1] + 1;
        *(longlong *)(lVar4 + 8) = lVar9;
        **(longlong **)(lVar9 + 8) = lVar9;
      }
    }
    plVar11 = (longlong *)*plVar12;
    *plVar12 = (longlong)plVar12;
    plVar12[1] = (longlong)plVar12;
    if (plVar11 != plVar12) {
      do {
        plVar5 = (longlong *)*plVar11;
        plVar6 = (longlong *)plVar11[3];
        if (plVar6 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar6 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          plVar12 = plStack_40;
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar6)(plVar6);
            LOCK();
            piVar2 = (int *)((longlong)plVar6 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            plVar12 = plStack_40;
            if (*piVar2 == 0) {
              (**(code **)(*plVar6 + 8))(plVar6);
              plVar12 = plStack_40;
            }
          }
        }
        __3_YAXPEAX_Z(plVar11);
        plVar11 = plVar5;
      } while (plVar5 != plVar12);
    }
    __3_YAXPEAX_Z(plVar12);
  }
  else {
    if (param_2 == 0x14) {
      plVar11 = (longlong *)*plStack_60;
      *plStack_60 = (longlong)plStack_60;
      plStack_60[1] = (longlong)plStack_60;
      uStack_58 = 0;
      if (plVar11 != plStack_60) {
        do {
          plVar11 = (longlong *)*plVar11;
          __3_YAXPEAX_Z();
        } while (plVar11 != plStack_60);
      }
      uVar8 = (**(code **)(*param_1 + 0x28))(param_1);
      FUN_1806985d0(uVar8,&plStack_50,param_3);
      if (plStack_50 != (longlong *)0x0) {
        (**(code **)(*plStack_50 + 0x128))(plStack_50,&plStack_60);
        uVar8 = (**(code **)(*param_1 + 0x28))(param_1);
        FUN_18069a5e0(uVar8,&plStack_60,param_4);
        plVar11 = plStack_48;
        if (plStack_48 != (longlong *)0x0) {
          LOCK();
          plVar12 = plStack_48 + 1;
          *(int *)plVar12 = (int)*plVar12 + -1;
          UNLOCK();
          if ((int)*plVar12 == 0) {
            (**(code **)*plStack_48)(plStack_48);
            LOCK();
            piVar2 = (int *)((longlong)plVar11 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_48 + 8))();
            }
          }
        }
        goto code_r0x00018069da56;
      }
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar10 = FUN_18057a310();
        FUN_18057a4b0(uVar10,4,&UNK_1807e9f90,&UNK_1807ea2c8,0x42,param_3);
      }
      plVar11 = plStack_48;
      if (plStack_48 != (longlong *)0x0) {
        LOCK();
        plVar12 = plStack_48 + 1;
        *(int *)plVar12 = (int)*plVar12 + -1;
        UNLOCK();
        if ((int)*plVar12 == 0) {
          (**(code **)*plStack_48)(plStack_48);
          LOCK();
          piVar2 = (int *)((longlong)plVar11 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_48 + 8))();
          }
        }
      }
    }
    else {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar10 = FUN_18057a310();
        FUN_18057a4b0(uVar10,4,&UNK_1807ea408,&UNK_1807ea2c8,0x4a,param_2,param_3);
      }
    }
    uVar10 = 0xe0000302;
  }
code_r0x00018069da56:
  plVar11 = (longlong *)*plStack_60;
  *plStack_60 = (longlong)plStack_60;
  plStack_60[1] = (longlong)plStack_60;
  uStack_58 = 0;
  if (plVar11 != plStack_60) {
    do {
      plVar11 = (longlong *)*plVar11;
      __3_YAXPEAX_Z();
    } while (plVar11 != plStack_60);
  }
  __3_YAXPEAX_Z(plStack_60);
  return uVar10;
}

