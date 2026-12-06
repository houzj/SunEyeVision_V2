
undefined8 *
FUN_180583e10(undefined8 *param_1,ulonglong param_2,ulonglong param_3,undefined8 *param_4,
             ulonglong param_5,ulonglong param_6)

{
  ulonglong uVar1;
  code *pcVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong lVar6;
  longlong lVar7;
  ulonglong uVar8;
  
  uVar1 = param_1[2];
  if ((uVar1 < param_2) || ((ulonglong)param_4[2] < param_5)) {
    __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
    pcVar2 = (code *)swi(3);
    puVar4 = (undefined8 *)(*pcVar2)();
    return puVar4;
  }
  uVar8 = uVar1 - param_2;
  if (uVar8 < param_3) {
    param_3 = uVar8;
  }
  uVar3 = param_4[2] - param_5;
  if (uVar3 < param_6) {
    param_6 = uVar3;
  }
  if (-param_6 - 1 <= uVar1 - param_3) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
    pcVar2 = (code *)swi(3);
    puVar4 = (undefined8 *)(*pcVar2)();
    return puVar4;
  }
  uVar3 = (uVar1 - param_3) + param_6;
  uVar8 = uVar8 - param_3;
  if (uVar1 < uVar3) {
    FUN_180578080(param_1,uVar3,0);
  }
  if (param_1 == param_4) {
    if (param_3 < param_6) {
      if (param_2 < param_5) {
        if (param_5 < param_2 + param_3) {
          puVar5 = param_1;
          puVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            puVar5 = (undefined8 *)*param_1;
            puVar4 = (undefined8 *)*param_1;
          }
          if (param_3 != 0) {
            memmove((longlong)puVar5 + param_2,(longlong)puVar4 + param_5,param_3);
          }
          puVar5 = param_1;
          puVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            puVar5 = (undefined8 *)*param_1;
            puVar4 = (undefined8 *)*param_1;
          }
          if (uVar8 != 0) {
            memmove((longlong)puVar5 + param_6 + param_2,(longlong)puVar4 + param_3 + param_2,uVar8)
            ;
          }
          puVar5 = param_1;
          puVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            puVar5 = (undefined8 *)*param_1;
            puVar4 = (undefined8 *)*param_1;
          }
          uVar8 = param_6 - param_3;
          if (uVar8 == 0) goto code_r0x000180584145;
          lVar7 = (longlong)puVar4 + param_6 + param_5;
          lVar6 = (longlong)puVar5 + param_3 + param_2;
        }
        else {
          puVar5 = param_1;
          puVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            puVar5 = (undefined8 *)*param_1;
            puVar4 = (undefined8 *)*param_1;
          }
          if (uVar8 != 0) {
            memmove((longlong)puVar5 + param_6 + param_2,(longlong)puVar4 + param_3 + param_2,uVar8)
            ;
          }
          puVar5 = param_1;
          puVar4 = param_1;
          if (0xf < (ulonglong)param_1[3]) {
            puVar5 = (undefined8 *)*param_1;
            puVar4 = (undefined8 *)*param_1;
          }
          if (param_6 == 0) goto code_r0x000180584145;
          lVar6 = (longlong)puVar5 + param_2;
          lVar7 = (longlong)puVar4 + param_6 + (param_5 - param_3);
          uVar8 = param_6;
        }
      }
      else {
        puVar5 = param_1;
        puVar4 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar5 = (undefined8 *)*param_1;
          puVar4 = (undefined8 *)*param_1;
        }
        if (uVar8 != 0) {
          memmove((longlong)puVar5 + param_6 + param_2,(longlong)puVar4 + param_3 + param_2,uVar8);
        }
        puVar5 = param_1;
        puVar4 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar5 = (undefined8 *)*param_1;
          puVar4 = (undefined8 *)*param_1;
        }
        if (param_6 == 0) goto code_r0x000180584145;
        lVar7 = (longlong)puVar4 + param_5;
        lVar6 = (longlong)puVar5 + param_2;
        uVar8 = param_6;
      }
    }
    else {
      puVar5 = param_1;
      puVar4 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar5 = (undefined8 *)*param_1;
        puVar4 = (undefined8 *)*param_1;
      }
      if (param_6 != 0) {
        memmove((longlong)puVar5 + param_2,(longlong)puVar4 + param_5,param_6);
      }
      puVar5 = param_1;
      puVar4 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar5 = (undefined8 *)*param_1;
        puVar4 = (undefined8 *)*param_1;
      }
      if (uVar8 == 0) goto code_r0x000180584145;
      lVar7 = (longlong)puVar4 + param_3 + param_2;
      lVar6 = (longlong)puVar5 + param_6 + param_2;
    }
    memmove(lVar6,lVar7,uVar8);
  }
  else {
    puVar5 = param_1;
    puVar4 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar5 = (undefined8 *)*param_1;
      puVar4 = (undefined8 *)*param_1;
    }
    if (uVar8 != 0) {
      memmove((longlong)puVar5 + param_6 + param_2,(longlong)puVar4 + param_3 + param_2,uVar8);
    }
    if (0xf < (ulonglong)param_4[3]) {
      param_4 = (undefined8 *)*param_4;
    }
    puVar4 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar4 = (undefined8 *)*param_1;
    }
    if (param_6 != 0) {
      func_0x000180746604((longlong)puVar4 + param_2,(longlong)param_4 + param_5,param_6);
    }
  }
code_r0x000180584145:
  param_1[2] = uVar3;
  puVar4 = param_1;
  if (0xf < (ulonglong)param_1[3]) {
    puVar4 = (undefined8 *)*param_1;
  }
  *(undefined1 *)((longlong)puVar4 + uVar3) = 0;
  return param_1;
}

