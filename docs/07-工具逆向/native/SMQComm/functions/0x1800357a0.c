// rea decompile_all
// name: thunk_FUN_1800357b0
// address: 0x1800357a0
// body: available
// range: 0x1800357a0-0x1800357a4 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int thunk_FUN_1800357b0(longlong param_1,longlong *param_2,undefined4 param_3)

{
  int *piVar1;
  char cVar2;
  uint uVar3;
  longlong *plVar4;
  longlong *plVar5;
  int iVar6;
  int iVar7;
  longlong lVar8;
  undefined8 uVar9;
  longlong *plVar10;
  longlong *plVar11;
  longlong *plVar12;
  bool bVar13;
  undefined1 auStack_e8 [32];
  longlong lStack_c8;
  longlong lStack_c0;
  longlong lStack_b8;
  uint uStack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  longlong *plStack_90;
  longlong *plStack_88;
  undefined8 uStack_80;
  longlong *plStack_78;
  longlong *plStack_70;
  undefined8 uStack_68;
  longlong lStack_60;
  longlong *plStack_58;
  longlong lStack_50;
  longlong *plStack_48;
  ulonglong uStack_40;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_40 = DAT_18005c000 ^ (ulonglong)auStack_e8;
  iVar6 = 0;
  plVar12 = (longlong *)(param_1 + 0x240);
  plStack_90 = param_2;
  plStack_88 = plVar12;
  FUN_1800281e0(plVar12);
  plVar4 = plStack_90;
  if (*(longlong *)(param_1 + 0x278) != 0) {
    uStack_a8 = 0x686b726d;
    uStack_a0 = 0;
    uStack_98 = 10;
    plStack_78 = (longlong *)**(longlong **)(param_1 + 0x270);
    if (plStack_78 != *(longlong **)(param_1 + 0x270)) {
      do {
        uVar3 = DAT_180874024;
        LOCK();
        UNLOCK();
        bVar13 = DAT_180874024 == 0xfffe;
        DAT_180874024 = DAT_180874024 + 1;
        if (bVar13) {
          LOCK();
          DAT_180874024 = 1;
          UNLOCK();
        }
        uStack_98._0_4_ = CONCAT22((short)uVar3,(undefined2)uStack_98);
        lStack_60 = 0;
        plStack_58 = (longlong *)0x0;
        lVar8 = FUN_180002910();
        plVar12 = *(longlong **)(lVar8 + 0x10);
        lStack_60 = *(longlong *)(lVar8 + 8);
        if (plVar12 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar12 + 1) = (int)plVar12[1] + 1;
          UNLOCK();
        }
        plStack_58 = plVar12;
        if (lStack_60 == 0) {
          plVar11 = plStack_78;
          if (plVar12 != (longlong *)0x0) {
            LOCK();
            plVar10 = plVar12 + 1;
            *(int *)plVar10 = (int)*plVar10 + -1;
            UNLOCK();
            if ((int)*plVar10 == 0) {
              (**(code **)*plVar12)(plVar12);
              LOCK();
              piVar1 = (int *)((longlong)plVar12 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar11 = plStack_78;
              if (*piVar1 == 0) {
                (**(code **)(*plVar12 + 8))(plVar12);
                plVar11 = plStack_78;
              }
            }
          }
        }
        else {
          iVar6 = *(int *)(lStack_60 + 0x40);
          if (plVar12 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar12 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            if ((int)*plVar11 == 0) {
              (**(code **)*plVar12)(plVar12);
              LOCK();
              piVar1 = (int *)((longlong)plVar12 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar12 + 8))(plVar12);
              }
            }
          }
          plVar11 = plStack_78;
          if (iVar6 < 2) {
            uVar9 = FUN_180002910();
            lStack_b8 = plVar11[4];
            lStack_c0 = CONCAT44(lStack_c0._4_4_,param_3);
            lStack_c8 = CONCAT44(lStack_c8._4_4_,0xb3);
            uStack_b0 = uVar3 & 0xffff;
            FUN_180002af0(uVar9,1,"[%s@%d] Send data len[%d]  socketid[%d]---seqNo[%d]",
                          "CMQCommPublish::SendToSubAllClient");
          }
        }
        lStack_c0 = CONCAT44(lStack_c0._4_4_,6000);
        lStack_c8 = plVar11[4];
        iVar6 = FUN_180032870(param_1,&uStack_a8,plVar4,param_3);
        plVar10 = plVar11;
        if (iVar6 != 0) {
          lStack_50 = 0;
          plStack_48 = (longlong *)0x0;
          lVar8 = FUN_180002910();
          plVar12 = *(longlong **)(lVar8 + 0x10);
          lStack_50 = *(longlong *)(lVar8 + 8);
          if (plVar12 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar12 + 1) = (int)plVar12[1] + 1;
            UNLOCK();
            plVar10 = plStack_78;
          }
          plStack_48 = plVar12;
          if (lStack_50 == 0) {
            if (plVar12 != (longlong *)0x0) {
              LOCK();
              plVar11 = plVar12 + 1;
              *(int *)plVar11 = (int)*plVar11 + -1;
              UNLOCK();
              plVar10 = plStack_78;
              if ((int)*plVar11 == 0) {
                (**(code **)*plVar12)(plVar12);
                LOCK();
                piVar1 = (int *)((longlong)plVar12 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                plVar10 = plStack_78;
                if (*piVar1 == 0) {
                  (**(code **)(*plVar12 + 8))(plVar12);
                  plVar10 = plStack_78;
                }
              }
            }
          }
          else {
            iVar7 = *(int *)(lStack_50 + 0x40);
            if (plVar12 != (longlong *)0x0) {
              LOCK();
              plVar10 = plVar12 + 1;
              *(int *)plVar10 = (int)*plVar10 + -1;
              UNLOCK();
              if ((int)*plVar10 == 0) {
                (**(code **)*plVar12)(plVar12);
                LOCK();
                piVar1 = (int *)((longlong)plVar12 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar12 + 8))(plVar12);
                }
              }
            }
            plVar10 = plStack_78;
            if (iVar7 < 5) {
              uVar9 = FUN_180002910();
              lStack_c0 = plVar11[4];
              lStack_c8 = CONCAT44(lStack_c8._4_4_,0xb7);
              FUN_180002af0(uVar9,4,"[%s@%d] Send Data to Client,Socket[%p]",
                            "CMQCommPublish::SendToSubAllClient");
              plVar10 = plStack_78;
            }
          }
        }
        plVar11 = plVar10;
        if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
          plVar11 = (longlong *)plVar10[2];
          if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
            cVar2 = *(char *)(*plVar11 + 0x19);
            plVar12 = (longlong *)*plVar11;
            while (plStack_78 = plVar11, cVar2 == '\0') {
              cVar2 = *(char *)(*plVar12 + 0x19);
              plVar11 = plVar12;
              plVar12 = (longlong *)*plVar12;
            }
          }
          else {
            cVar2 = *(char *)(plVar10[1] + 0x19);
            plVar5 = (longlong *)plVar10[1];
            plVar12 = plVar10;
            while ((plVar11 = plVar5, plStack_78 = plVar11, cVar2 == '\0' &&
                   (plVar12 == (longlong *)plVar11[2]))) {
              cVar2 = *(char *)(plVar11[1] + 0x19);
              plVar5 = (longlong *)plVar11[1];
              plVar12 = plVar11;
            }
          }
        }
        plVar12 = plStack_88;
        plStack_90 = plVar10;
      } while (plVar11 != *(longlong **)(param_1 + 0x270));
    }
  }
  uStack_68 = 0;
  plStack_70 = plVar12 + 3;
  iVar7 = _Mtx_lock();
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  uStack_68 = CONCAT71(uStack_68._1_7_,1);
  *plVar12 = *plVar12 + -1;
  if (((*plVar12 == 0) && (plVar12[1] != 0)) && (iVar7 = _Cnd_signal(plVar12 + 4), iVar7 != 0)) {
    std::_Throw_C_error(iVar7);
  }
  iVar7 = _Mtx_unlock(plStack_70);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  return iVar6;
}

