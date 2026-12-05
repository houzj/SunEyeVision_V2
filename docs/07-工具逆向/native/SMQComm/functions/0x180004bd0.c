// rea decompile_all
// name: FUN_180004bd0
// address: 0x180004bd0
// body: available
// range: 0x180004bd0-0x180005207 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

char FUN_180004bd0(longlong param_1,ushort param_2,DWORD param_3)

{
  longlong *plVar1;
  int *piVar2;
  ushort uVar3;
  char cVar4;
  int iVar5;
  DWORD DVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined8 *puVar9;
  HANDLE pvVar10;
  longlong lVar11;
  undefined8 uVar12;
  undefined8 *puVar13;
  longlong *plVar14;
  undefined1 auStack_c8 [32];
  longlong local_a8;
  char *local_a0;
  longlong local_98;
  longlong local_90;
  ushort local_88 [4];
  undefined4 local_80 [2];
  undefined8 local_78;
  undefined8 *local_70;
  _RTL_CRITICAL_SECTION local_68;
  ulonglong local_40;
  
  local_78 = 0xfffffffffffffffe;
  local_40 = DAT_18005c000 ^ (ulonglong)auStack_c8;
  if (*(longlong *)(param_1 + 0xe0) == 0) {
    cVar4 = FUN_180002bf0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_180002910();
      local_a0 = "m_pIocp is null";
      local_a8 = CONCAT44(local_a8._4_4_,0x281);
      FUN_180002af0(uVar7,4,"[%s@%d] %s","CMQCommBaseClient::RegisterToServer");
    }
    LOCK();
    piVar2 = (int *)(param_1 + 0x1b0);
    iVar5 = *piVar2;
    *piVar2 = *piVar2;
    UNLOCK();
    if (iVar5 != 0) {
      LOCK();
      *(int *)(param_1 + 0x1b0) = *(int *)(param_1 + 0x1b0) + -1;
      UNLOCK();
    }
    return '\x04';
  }
  puVar13 = (undefined8 *)0x0;
  local_80[0] = 0;
  uVar7 = FUN_180005ca0();
  lVar8 = FUN_18002cc70(uVar7,0x18,local_80);
  if (lVar8 == 0) {
    cVar4 = FUN_180002bf0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_180002910();
      local_a0 = (char *)CONCAT44(local_a0._4_4_,0x18);
      local_a8 = CONCAT44(local_a8._4_4_,0x28d);
      FUN_180002af0(uVar7,4,"[%s@%d] malloc memory failed,len[%d]",
                    "CMQCommBaseClient::RegisterToServer");
    }
    LOCK();
    piVar2 = (int *)(param_1 + 0x1b0);
    iVar5 = *piVar2;
    *piVar2 = *piVar2;
    UNLOCK();
    if (iVar5 != 0) {
      LOCK();
      *(int *)(param_1 + 0x1b0) = *(int *)(param_1 + 0x1b0) + -1;
      UNLOCK();
    }
    return '\x03';
  }
  local_88[0] = 0;
  cVar4 = FUN_180030c20(lVar8,param_2,local_88);
  if (cVar4 == '\0') {
    cVar4 = FUN_180002bf0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_180002910();
      local_a8 = CONCAT44(local_a8._4_4_,0x29c);
      FUN_180002af0(uVar7,4,"[%s@%d] package msg failed","CMQCommBaseClient::RegisterToServer");
    }
    cVar4 = '\n';
    goto LAB_180005171;
  }
  local_70 = (undefined8 *)0x0;
  local_68.DebugInfo = (PRTL_CRITICAL_SECTION_DEBUG)0x0;
  local_68.LockCount = 0;
  local_68.RecursionCount = 0;
  local_68.OwningThread = (HANDLE)0x0;
  local_68.LockSemaphore = (HANDLE)0x0;
  local_68.SpinCount = 0;
  puVar9 = (undefined8 *)FUN_18003ef84(0x58,&DAT_18005ec89);
  if (puVar9 != (undefined8 *)0x0) {
    *puVar9 = shared_object::vftable;
    *(undefined4 *)(puVar9 + 1) = 0;
    *(undefined1 *)((longlong)puVar9 + 0xc) = 0;
    *puVar9 = CContext::vftable;
    puVar9[7] = 0xf;
    puVar9[6] = 0;
    *(undefined1 *)(puVar9 + 4) = 0;
    puVar9[9] = 0;
    *(undefined4 *)(puVar9 + 10) = 0;
    puVar9[3] = 0;
    puVar9[2] = 0;
    *(undefined4 *)(puVar9 + 8) = 0;
    pvVar10 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCSTR)0x0);
    puVar9[2] = pvVar10;
    puVar13 = puVar9;
  }
  FUN_1800383d0(&local_68);
  uVar3 = local_88[0];
  if (puVar13 != (undefined8 *)0x0) {
    LOCK();
    *(int *)(puVar13 + 1) = *(int *)(puVar13 + 1) + 1;
    UNLOCK();
  }
  *(uint *)(puVar13 + 8) = (uint)param_2;
  *(uint *)((longlong)puVar13 + 0x1c) = (uint)local_88[0];
  local_70 = puVar13;
  uVar7 = FUN_180005d60();
  FUN_180026dd0(uVar7,uVar3,&local_70);
  local_a0 = (char *)CONCAT44(local_a0._4_4_,500);
  local_a8 = 0;
  iVar5 = FUN_18002bd90(*(undefined8 *)(param_1 + 0xe0),lVar8,0x18);
  if (iVar5 < 0) {
    cVar4 = '\x06';
    if (local_70 != (undefined8 *)0x0) {
      LOCK();
      piVar2 = (int *)(local_70 + 1);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if ((*piVar2 == 0) && (*(char *)((longlong)local_70 + 0xc) == '\0')) {
        *(undefined1 *)((longlong)local_70 + 0xc) = 1;
        (**(code **)*local_70)(local_70,1);
      }
    }
  }
  else {
    puVar13 = *(undefined8 **)(param_1 + 0xe0);
    puVar13[5] = 0x18;
    puVar13[4] = 0;
    *(undefined1 *)((longlong)puVar13 + 0x32) = 1;
    *(undefined1 *)(puVar13 + 6) = 0;
    *puVar13 = 0;
    puVar13[1] = 0;
    puVar13[2] = 0;
    *(undefined1 *)(*(longlong *)(param_1 + 0xe0) + 0x30) = 1;
    local_a8 = *(longlong *)(param_1 + 0xe0);
    iVar5 = FUN_18002bf60(local_a8,local_a8,*(undefined4 *)(local_a8 + 0x28),FUN_18002e110);
    if (iVar5 < 0) {
      cVar4 = FUN_180002bf0(4);
      if (cVar4 != '\0') {
        lVar11 = *(longlong *)(*(longlong *)(param_1 + 0xe0) + 0x40);
        uVar7 = FUN_180002910();
        local_a0 = (char *)CONCAT44(local_a0._4_4_,iVar5);
        local_a8 = CONCAT44(local_a8._4_4_,0x2b4);
        local_98 = lVar11;
        FUN_180002af0(uVar7,4,"[%s@%d] recv data ret error[%d],socket id[%d]",
                      "CMQCommBaseClient::RegisterToServer");
      }
      cVar4 = '\x06';
      if (local_70 != (undefined8 *)0x0) {
        LOCK();
        piVar2 = (int *)(local_70 + 1);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if ((*piVar2 == 0) && (*(char *)((longlong)local_70 + 0xc) == '\0')) {
          *(undefined1 *)((longlong)local_70 + 0xc) = 1;
          (**(code **)*local_70)(local_70,1);
        }
      }
    }
    else {
      lVar11 = FUN_180002910();
      plVar14 = *(longlong **)(lVar11 + 0x10);
      lVar11 = *(longlong *)(lVar11 + 8);
      if (plVar14 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar14 + 1) = (int)plVar14[1] + 1;
        UNLOCK();
      }
      if (lVar11 == 0) {
        if (plVar14 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar14 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar14)(plVar14);
            LOCK();
            piVar2 = (int *)((longlong)plVar14 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar14 + 8))(plVar14);
            }
          }
        }
      }
      else {
        iVar5 = *(int *)(lVar11 + 0x40);
        if (plVar14 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar14 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar14)(plVar14);
            LOCK();
            piVar2 = (int *)((longlong)plVar14 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar14 + 8))(plVar14);
            }
          }
        }
        if (iVar5 < 3) {
          lVar11 = *(longlong *)(*(longlong *)(param_1 + 0xe0) + 0x40);
          uVar7 = FUN_180002910();
          local_a0 = (char *)CONCAT44(local_a0._4_4_,param_3);
          local_a8 = CONCAT44(local_a8._4_4_,0x2b9);
          local_98 = lVar11;
          FUN_180002af0(uVar7,2,"[%s@%d] Send Register cmd succ,wait rsp timeout[%d],socketid[%d]",
                        "CMQCommBaseClient::RegisterToServer");
        }
      }
      if (500 < (int)param_3) {
        param_3 = 500;
      }
      if (param_3 == 0) {
        param_3 = 500;
      }
      if ((HANDLE)local_70[2] == (HANDLE)0x0) {
        cVar4 = FUN_180002bf0(4);
        if (cVar4 != '\0') {
          DVar6 = GetLastError();
          uVar7 = FUN_180002910();
          local_a0 = (char *)CONCAT44(local_a0._4_4_,DVar6);
          local_a8 = CONCAT44(local_a8._4_4_,0x2f);
          FUN_180002af0(uVar7,4,"[%s@%d] Create Event Failed .Error[%d]","CContext::Wait");
        }
LAB_1800050e2:
        cVar4 = FUN_180002bf0(4);
        if (cVar4 != '\0') {
          plVar14 = (longlong *)(param_1 + 0x110);
          if (0xf < *(ulonglong *)(param_1 + 0x128)) {
            plVar14 = (longlong *)*plVar14;
          }
          uVar7 = *(undefined8 *)(*(longlong *)(param_1 + 0xe0) + 0x40);
          uVar12 = FUN_180002910();
          local_a8 = CONCAT44(local_a8._4_4_,0x2c8);
          local_a0 = (char *)uVar7;
          local_98 = (longlong)plVar14;
          FUN_180002af0(uVar12,4,
                        "[%s@%d] recv register rsp timeout,socket id[%d],m_strServerAddr[%s]",
                        "CMQCommBaseClient::RegisterToServer");
        }
        cVar4 = '\t';
      }
      else {
        DVar6 = WaitForSingleObject((HANDLE)local_70[2],param_3);
        if (DVar6 != 0) goto LAB_1800050e2;
        iVar5 = *(int *)(local_70 + 3);
        cVar4 = FUN_180002bf0(2);
        if (cVar4 != '\0') {
          plVar14 = (longlong *)(param_1 + 0x110);
          if (0xf < *(ulonglong *)(param_1 + 0x128)) {
            plVar14 = (longlong *)*plVar14;
          }
          lVar11 = *(longlong *)(*(longlong *)(param_1 + 0xe0) + 0x40);
          uVar7 = FUN_180002910();
          local_a0 = (char *)CONCAT44(local_a0._4_4_,iVar5);
          local_a8 = CONCAT44(local_a8._4_4_,0x2c3);
          local_98 = lVar11;
          local_90 = (longlong)plVar14;
          FUN_180002af0(uVar7,2,
                        "[%s@%d] recv register rsp status[%d],socket id[%d],m_strServerAddr[%s]",
                        "CMQCommBaseClient::RegisterToServer");
        }
        cVar4 = iVar5 != 1;
      }
      if (local_70 != (undefined8 *)0x0) {
        LOCK();
        piVar2 = (int *)(local_70 + 1);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if ((*piVar2 == 0) && (*(char *)((longlong)local_70 + 0xc) == '\0')) {
          *(undefined1 *)((longlong)local_70 + 0xc) = 1;
          (**(code **)*local_70)(local_70,1);
        }
      }
    }
  }
  DeleteCriticalSection(&local_68);
LAB_180005171:
  uVar7 = FUN_180005ca0();
  FUN_18002d0b0(uVar7,lVar8,local_80[0]);
  uVar7 = FUN_180005d60();
  FUN_180027170(uVar7,local_88[0]);
  if (cVar4 == '\0') {
    FUN_180004870(param_1);
    LOCK();
    piVar2 = (int *)(param_1 + 0x1b0);
    iVar5 = *piVar2;
    *piVar2 = *piVar2;
    UNLOCK();
    if (iVar5 != 0) {
      LOCK();
      *(int *)(param_1 + 0x1b0) = *(int *)(param_1 + 0x1b0) + -1;
      UNLOCK();
    }
  }
  else {
    LOCK();
    piVar2 = (int *)(param_1 + 0x1b0);
    iVar5 = *piVar2;
    *piVar2 = *piVar2;
    UNLOCK();
    if (iVar5 != 0) {
      LOCK();
      *(int *)(param_1 + 0x1b0) = *(int *)(param_1 + 0x1b0) + -1;
      UNLOCK();
    }
    if (*(char *)(param_1 + 0x108) != '\0') {
      FUN_180005220(param_1);
    }
  }
  return cVar4;
}

