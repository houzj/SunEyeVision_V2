
undefined8 FUN_180583a80(longlong *param_1,longlong *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  undefined1 auStack_80 [104];
  
  uVar6 = 0xfffffffffffffffe;
  puVar4 = (undefined8 *)0x0;
  if (*param_1 == 0) {
    puVar2 = (undefined8 *)__2_YAPEAX_K_Z(0x30);
    puVar5 = puVar4;
    if (puVar2 != (undefined8 *)0x0) {
      lVar1 = *param_2;
      if (lVar1 == 0) {
        puVar3 = &UNK_1807c90ad;
      }
      else {
        puVar3 = *(undefined **)(lVar1 + 0x28);
        if (puVar3 == (undefined *)0x0) {
          puVar3 = (undefined *)(lVar1 + 0x30);
        }
      }
      uVar6 = __0_Locinfo_std__QEAA_PEBD_Z(auStack_80,puVar3,param_3,param_4,uVar6);
      puVar4 = (undefined8 *)0x1;
      __0facet_locale_std__IEAA__K_Z(puVar2,0);
      *puVar2 = &UNK_1807c9018;
      FUN_180584190(puVar2,uVar6);
      puVar5 = puVar2;
    }
    *param_1 = (longlong)puVar5;
    if (puVar4 != (undefined8 *)0x0) {
      __1_Locinfo_std__QEAA_XZ(auStack_80);
    }
  }
  return 4;
}

