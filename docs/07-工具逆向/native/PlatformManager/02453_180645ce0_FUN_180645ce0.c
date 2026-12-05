
void FUN_180645ce0(longlong param_1,longlong param_2)

{
  undefined4 uVar1;
  longlong *plVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined8 *puVar5;
  
  uVar1 = uRam00000001808793c8;
  *(longlong *)(param_1 + 8) = param_2;
  *(undefined4 *)(param_1 + 0x58) = uVar1;
  plVar2 = (longlong *)
           __New_Locimp__Locimp_locale_std__CAPEAV123_AEBV123__Z(*(undefined8 *)(param_1 + 0x10));
  if (param_2 != 0) {
    uVar3 = __Bid_locale_std__QEAA_KXZ(_id___codecvt__WDH_std__2V0locale_2_A_exref);
    __Addfac__Locimp_locale_std__AEAAXPEAVfacet_23__K_Z(plVar2,param_2,uVar3);
    lVar4 = __Getcat___codecvt__WDH_std__SA_KPEAPEBVfacet_locale_2_PEBV42__Z(0,0);
    if (lVar4 != -1) {
      *(undefined4 *)(plVar2 + 4) = 0;
      __4___Yarn_D_std__QEAAAEAV01_PEBD_Z(plVar2 + 5,&UNK_1807d5258);
    }
  }
  if (*(longlong **)(param_1 + 0x10) != plVar2) {
    puVar5 = (undefined8 *)(**(code **)(**(longlong **)(param_1 + 0x10) + 0x10))();
    if (puVar5 != (undefined8 *)0x0) {
      (**(code **)*puVar5)(puVar5,1);
    }
    *(longlong **)(param_1 + 0x10) = plVar2;
    (**(code **)(*plVar2 + 8))(plVar2);
  }
  if (plVar2 != (longlong *)0x0) {
    puVar5 = (undefined8 *)(**(code **)(*plVar2 + 0x10))(plVar2);
    if (puVar5 != (undefined8 *)0x0) {
      (**(code **)*puVar5)(puVar5,1);
    }
  }
  *(undefined8 *)(param_1 + 0x60) = 0;
  return;
}

