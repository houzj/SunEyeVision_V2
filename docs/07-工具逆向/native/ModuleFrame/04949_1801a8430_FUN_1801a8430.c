
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801a8430(undefined8 *param_1)

{
  void *pvVar1;
  int *piVar2;
  longlong lVar3;
  bool bVar4;
  undefined1 auStack_128 [32];
  undefined4 local_108;
  int local_100 [2];
  longlong local_f8 [4];
  undefined8 *local_d8;
  undefined8 local_d0;
  undefined8 uStack_c8;
  undefined8 local_c0;
  undefined8 uStack_b8;
  undefined8 local_b0;
  undefined8 *local_a8;
  int local_a0 [2];
  undefined8 uStack_98;
  undefined8 local_80;
  undefined8 uStack_78;
  int local_70 [2];
  undefined8 local_68;
  undefined8 uStack_60;
  undefined8 local_58;
  undefined8 uStack_50;
  undefined8 local_48;
  int local_40;
  int iStack_3c;
  int iStack_38;
  int iStack_34;
  int local_30;
  int iStack_2c;
  int iStack_28;
  int iStack_24;
  int local_20;
  int iStack_1c;
  int iStack_18;
  int iStack_14;
  ulonglong local_10;
  
  local_b0 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  local_108 = 0;
  *param_1 = google::protobuf::internal::DynamicMapField::vftable;
  local_a8 = param_1;
  FUN_1801ad420(param_1 + 7,local_100);
  do {
    if (*(char *)((longlong)param_1 + 0x44) == '\0') {
      local_d0 = 0;
      uStack_b8 = 0;
      local_70[0] = 2;
      local_68 = 0;
      uStack_60 = uStack_c8;
      local_58 = local_c0;
      uStack_50 = 0;
      local_48 = 0;
      piVar2 = local_70;
    }
    else {
      local_a0[0] = 1;
      uStack_98 = 0;
      local_80 = 0;
      uStack_78 = *(undefined8 *)param_1[9];
      piVar2 = local_a0;
    }
    local_40 = *piVar2;
    iStack_3c = piVar2[1];
    iStack_38 = (int)*(longlong *)(piVar2 + 2);
    iStack_34 = piVar2[3];
    local_30 = piVar2[4];
    iStack_2c = piVar2[5];
    iStack_28 = piVar2[6];
    iStack_24 = piVar2[7];
    local_20 = piVar2[8];
    iStack_1c = piVar2[9];
    iStack_18 = piVar2[10];
    iStack_14 = piVar2[0xb];
    if (local_100[0] == local_40) {
      if (local_100[0] == 0) {
LAB_1801a8564:
        FUN_1801ad650(param_1 + 7);
        FUN_1801a8200(param_1 + 7);
        *param_1 = google::protobuf::internal::MapFieldBase::vftable;
        pvVar1 = (void *)param_1[2];
        if ((pvVar1 != (void *)0x0) && (param_1[1] == 0)) {
          FUN_1801b3dc0(pvVar1);
          operator_delete(pvVar1);
        }
        FUN_180193c80(param_1 + 5);
        return;
      }
      if (local_100[0] == 1) {
        bVar4 = local_d8 == *(undefined8 **)(piVar2 + 10);
      }
      else {
        bVar4 = local_f8[0] == *(longlong *)(piVar2 + 2);
      }
      if (bVar4) goto LAB_1801a8564;
    }
    if (local_100[0] == 1) {
      lVar3 = local_d8[4];
    }
    else {
      lVar3 = *(longlong *)(local_f8[0] + 0x10);
    }
    FUN_1801a9230(lVar3 + 0x10);
    if (local_100[0] == 1) {
      local_d8 = (undefined8 *)*local_d8;
    }
    else {
      FUN_1801a89c0(local_f8);
    }
  } while( true );
}

