// rea decompile_all
// name: FUN_18002c900
// address: 0x18002c900
// body: available
// range: 0x18002c900-0x18002caae inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18002caae with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18002c900(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  code *pcVar5;
  longlong lVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  
  FUN_18002c5b0(param_1,5000,0x400);
  FUN_18002c5b0(param_1,2000,0x800);
  FUN_18002c5b0(param_1,500,0x2800);
  FUN_18002c5b0(param_1,100,0x10000);
  FUN_18002c5b0(param_1,10,0x80000);
  FUN_18002c5b0(param_1,5,0x100000);
  FUN_18002c5b0(param_1,2,0x200000);
  uVar8 = 0;
  if (*(longlong *)(param_1 + 0x58) - *(longlong *)(param_1 + 0x50) >> 2 != 0) {
    do {
      lVar6 = FUN_180002910();
      plVar4 = *(longlong **)(lVar6 + 0x10);
      lVar6 = *(longlong *)(lVar6 + 8);
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar4 + 1) = (int)plVar4[1] + 1;
        UNLOCK();
      }
      if (lVar6 == 0) {
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar4 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar4)(plVar4);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
            }
          }
        }
      }
      else {
        iVar3 = *(int *)(lVar6 + 0x40);
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar4 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar4)(plVar4);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
            }
          }
        }
        if (iVar3 < 3) {
          lVar6 = *(longlong *)(param_1 + 0x50);
          if ((ulonglong)(*(longlong *)(param_1 + 0x58) - lVar6 >> 2) <= uVar8) {
            std::_Xout_of_range("invalid vector<T> subscript");
            pcVar5 = (code *)swi(3);
            (*pcVar5)();
            return;
          }
          uVar7 = FUN_180002910();
          FUN_180002af0(uVar7,2,"[%s@%d] index i[%d]---size[%d]","CMemPool::InitMemPool",0x58,uVar8,
                        *(undefined4 *)(lVar6 + uVar8 * 4));
        }
      }
      uVar8 = uVar8 + 1;
    } while (uVar8 < (ulonglong)(*(longlong *)(param_1 + 0x58) - *(longlong *)(param_1 + 0x50) >> 2)
            );
  }
  return;
}

